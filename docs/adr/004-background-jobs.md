# ADR 004: Background jobs with Hangfire

## Problem

Customers should get emails: a confirmation after booking, an email after cancel and a reminder before the appointment.

The simplest way is to send the email right inside the booking request. The task asked to try it first and see what breaks. We skipped building that version (agreed), but the problems are clear:

- If the mail server is slow (say 5 seconds), the "Book" button hangs 5 seconds.
- If the mail server is down, the appointment is already saved, but sending throws and the customer gets 500. He thinks the booking failed, tries again and gets 409 - the slot is taken by himself. He doesn't know if he is booked or not.

The main thing is the booking, the email is secondary. A broken secondary thing should not break the main one.

## Decision

Emails are sent in the background with Hangfire.

- The request saves the appointment, puts a job into the queue and answers right away (201).
- Hangfire stores jobs in our PostgreSQL, in a separate schema `hangfire`, so jobs survive an API restart and don't mix with our tables.
- The Hangfire server runs inside the API process (`AddHangfireServer`).
- Application doesn't know about Hangfire. It only knows `IBackgroundJobs` (enqueue / schedule / delete) and `IEmailSender`. Hangfire and MailKit are only in Infrastructure. In tests `IBackgroundJobs` is replaced with `FakeBackgroundJobs`.

Checked live: stopped Mailpit and booked - the booking was instant, the job failed and went to retries. Started Mailpit - the retry passed and the email arrived.

## Jobs we have

| Job | Kind | When |
|---|---|---|
| `SendAppointmentEmailJob.SendConfirmationAsync` | fire-and-forget | after booking |
| `SendAppointmentEmailJob.SendCancellationAsync` | fire-and-forget | after cancel |
| `SendAppointmentEmailJob.SendReminderAsync` | delayed (scheduled) | `startTime - Reminders:Offset` |
| `AutoCompleteAppointmentsJob.RunAsync` | recurring, id `auto-complete-appointments` | CRON from `Jobs:AutoCompleteCron`, every 15 min |

## Only the id goes into the job

Jobs get only the appointment id and load fresh data from the database when they run:

- the job can run minutes or a day later, the business address or the appointment status may have changed;
- Hangfire stores arguments as JSON in its tables - an id is small and has no personal data (email, name);
- if a DTO class changes, old jobs with old JSON could fail to read. An id never changes.

## Retries

Hangfire's default is 10 attempts with growing delays (seconds at first, then minutes, then hours). We set a global filter with 5 attempts (`AutomaticRetryAttribute { Attempts = 5 }`) - for an email 5 tries over some time is enough. After the last attempt the job goes to **Failed**. After fixing the cause (for example starting the mail server) you can press **Requeue** in the dashboard.

Which errors are retried and which are not:

- Mail server down - a temporary error. `SmtpEmailSender` has no try/catch on purpose: the exception goes to Hangfire, it marks the job failed and retries.
- Appointment not found, customer has no email - retrying won't help. The job writes a warning and just returns, so the job is "succeeded" and not retried.

## Retries need idempotency

If jobs can run again, running twice must not do the thing twice. For the reminder:

- `appointments.reminder_sent_at` is set after the email is sent;
- before sending the job checks it - if it's already set, it does nothing.

Checked live: requeued an already sent reminder -> `Reminder skipped: already sent`, no second email.

We set the mark after sending, not before. If the process dies between sending and saving the mark, the customer can get two reminders. If we did it the other way, he could get none. Two is better than zero. This is "at least once" delivery.

Confirmation and cancel emails are not fully idempotent (no "sent" mark). A retry happens only when sending failed, so a duplicate is possible only in the rare "sent but crashed before finishing" case. Fine for now.

## Reminder

- On booking we schedule a delayed job and store its id in `appointments.reminder_job_id`.
- On cancel we delete that job.
- The job itself also checks that the appointment is still `Confirmed` and not in the past (defense in depth - delete could fail or race with the cancel).
- If the appointment is less than `Reminders:Offset` away (24h), we don't send a reminder at all - the customer just got the confirmation (product decision).
- For the demo `Reminders:Offset` is 2 minutes in `appsettings.Development.json`.
- We pass a delay ("in 2 days") to Hangfire, not an exact time, because our times are local without time zone and Hangfire works in UTC.

## Auto-complete

Recurring job every 15 minutes: `Confirmed` appointments that ended more than 1 hour ago become `Completed`. Uses the same domain method `Appointment.Complete` as the owner's button. Works in batches of 500. `BusinessDay.AppointmentsCount` doesn't change, because a completed appointment still takes its slot (the owner's button doesn't change it either).

Registered with `RecurringJob.AddOrUpdate` and a stable id, so restarting the API doesn't create duplicates. If we run 3 copies of the API, Hangfire takes a lock in the shared storage, so a recurring job runs on one server only.

Daily stats from the same task were skipped (agreed).

## Dashboard

`/hangfire` shows queued, scheduled, succeeded, failed jobs and retries, and lets you requeue or trigger jobs.

- Only in Development, with our own `DevDashboardAuthorizationFilter` that allows everyone. The API listens only on localhost.
- It must be registered before `UseAuthorization`: we have a fallback policy "only logged in users", and otherwise it answered 401 before Hangfire even checked anything.
- For production it would need a real filter that checks the Admin role (the dashboard is a normal page, the browser doesn't send our JWT there, so it would need a cookie or similar). Not done.

## Risks we accept

- Saving the appointment and enqueueing the job are two separate steps. If the API dies right between them, the email is not sent. The proper fix is the Outbox pattern (save the job in the same transaction) - week 7.
- After `ScheduleReminderEmail` we save `reminder_job_id` with a second `SaveChanges`. If that fails, cancel can't delete the job - but the job checks the status itself and won't send.
