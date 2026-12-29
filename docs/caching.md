# Caching

Notes for myself about what we cache in Redis, why, and how it gets reset.

## How it works

We use cache-aside: the code looks in Redis first. If the key is there (hit) we return it. If not (miss) we go to the database, put a copy in Redis with a TTL and return it. Redis never goes to the database by itself.

- `ICacheService` is in Application, `RedisCacheService` (on top of `IDistributedCache`) is in Infrastructure.
- All keys are built in one place - `CacheKeys` - so the code that puts a value and the code that deletes it use exactly the same string.
- Redis adds the prefix `appointme:` to every key (`InstanceName`).
- TTLs are in `appsettings.json`, section `Cache` (`CacheOptions`, checked on start).
- Why Redis and not `IMemoryCache`: the API is planned to run in 2-3 copies behind a load balancer. Memory cache lives inside one process, so each copy would have its own cache and a reset in one copy wouldn't reach the others. Redis is one shared cache for all copies.

## What we cache

| What | Endpoint | Key | TTL | Reset when | Why this TTL |
|---|---|---|---|---|---|
| Business page (business + services) | `GET /api/businesses/{id}` | `business:{id}:details` | 10 min | the business, one of its services or its working hours is added / changed / deleted | Opened all the time, changed rarely. We have reset on save, so TTL is only a safety net in case a reset is missed. |
| Categories list | `GET /api/categories` | `categories:all` | 60 min | a category is added / changed / deleted (admin) | Needed on every page with filters, but admin changes it maybe once a month. |
| Cities list | `GET /api/cities` | `cities:all` | 10 min | any business is added / changed / deleted | There is no cities table, the list is built from `Business.City`. A new business in a new city can appear any time, so shorter TTL. |
| Available slots | `GET .../slots` | - | not cached | - | See below. |

## How the reset works

`CacheInvalidationInterceptor` (EF Core `SaveChangesInterceptor`, in Infrastructure) is called by EF on every `SaveChanges`:

1. Before saving it looks into `ChangeTracker` and collects keys for every changed `Business`, `Service`, `WorkingHours` and `Category`.
2. After a successful save it deletes these keys from Redis.
3. If the save fails it just forgets the keys - the data didn't change, so nothing to reset.

So I didn't have to add "remove from cache" in every controller or service that saves something. Any save goes through EF, so it goes through the interceptor.

Checked live: changed a service price in the owner dashboard -> `Cache removed business:...:details` in the log -> next request was a miss and showed the new price.

Known trade-off: the business page also shows the category name. If admin renames a category, the categories list is reset right away, but business pages can show the old name up to 10 min. Categories are renamed very rarely, and resetting all business pages of a category is more work than it's worth.

Small over-reset: any change of a business also resets the cities list, even if the city didn't change. It's one extra DB query, checking "did the city really change" is not worth it.

## If Redis is down

`RedisCacheService` catches Redis errors, writes a Warning and returns "nothing in cache", so the code just goes to the database. The site keeps working, only slower. Timeouts to Redis are 1 second so a dead Redis doesn't hang requests for long. (Next step could be a circuit breaker - not done.)

## Why we don't cache slots

(The spike from T04, short version.)

- Slots change with every booking and every cancel, and also when the owner changes working hours or a service duration.
- They also change just because time passes: a 14:00 slot can't be booked at 14:05, but nothing changed in the database. No event to reset the cache on, only TTL.
- So TTL would have to be a few seconds - almost every request would be a miss anyway.
- A stale list doesn't cause double booking (the unique index from W03 stops it with 409), but the customer picks a "free" slot and gets an error. Bad UX.
- Slot calculation is already cheap: one query for the day's appointments + math in memory.

Decision: don't cache. If slots ever become slow, first check indexes, then maybe cache only working hours and services and still count appointments live.

## How to look into Redis

```
docker exec -it appointme-redis redis-cli
KEYS *
TTL appointme:categories:all
exit
```
