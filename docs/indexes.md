# Indexes

Notes for the indexes task. Full plans are in `explain-before.txt` and `explain-after.txt`, the script is `explain.sql`.

## How to run it

```
docker cp docs/explain.sql appointme-postgres:/tmp/explain.sql
docker exec appointme-postgres sh -c 'psql -U "$POSTGRES_USER" -d "$POSTGRES_DB" -f /tmp/explain.sql'
```

The script takes a real business and a real customer from the database and runs `EXPLAIN ANALYZE` for three queries. Then it runs them again with `SET enable_seqscan = off`, to see which index the planner would use.

## What was added

Migration `AddSearchIndexes`:

| Index | For which query |
|---|---|
| `appointments (business_id, start_time)` | slots: appointments of one business for one day |
| `appointments (customer_id, start_time)` | "My appointments": appointments of one customer sorted by time |
| `businesses (lower(city))` | business list filtered by city |

The old single column indexes `appointments(business_id)` and `appointments(customer_id)` were removed, because the new ones start with the same column and can do the same job.

`businesses(category_id)` was already there (EF creates indexes for foreign keys), so I didn't add a new one.

The city index is on `lower(city)` and not on `city`, because the query compares `lower(city) = lower(@city)` (case-insensitive). An index on plain `city` can't be used for `lower(city)`, the index has to match the expression in `WHERE`. EF can't describe this with `HasIndex`, so it's written as raw SQL in the migration.

## 1. Slots

Before (seq scan off):

```
Index Scan using ix_appointments_business_id on appointments a
  Index Cond: (business_id = '...')
  Filter: (status <> 'Cancelled' AND start_time >= '2026-12-20' AND start_time < '2026-12-21')
```

After (seq scan off):

```
Index Scan using ix_appointments_business_id_start_time on appointments a
  Index Cond: (business_id = '...' AND start_time >= '2026-12-20' AND start_time < '2026-12-21')
  Filter: (status <> 'Cancelled')
```

Before, the index only found all appointments of the business, and then every one of them was checked for the date. Now both the business and the date range are in `Index Cond`, so the database jumps straight to this business on this day. Only the status is still checked row by row, which is fine because a day has just a few appointments.

## 2. My appointments

Before (seq scan off):

```
Sort  (Sort Key: start_time, id)
  -> Index Scan using ix_appointments_customer_id
       Index Cond: (customer_id = '...')
       Filter: (start_time >= now())
       Rows Removed by Filter: 4
```

After (seq scan off):

```
Incremental Sort  (Sort Key: start_time, id, Presorted Key: start_time)
  -> Index Scan using ix_appointments_customer_id_start_time
       Index Cond: (customer_id = '...' AND start_time >= now())
```

Before, the database read all appointments of the customer, threw away the past ones (`Rows Removed by Filter: 4`) and sorted the rest. Now it reads only the upcoming ones, and they already come sorted by `start_time` from the index (`Presorted Key: start_time`), so the sort is almost free.

## 3. Business list (city + category)

Before and after (seq scan off) the plan is the same:

```
Bitmap Index Scan on ix_businesses_category_id  (Index Cond: category_id = 1)
  Filter: (is_active AND lower(city) = 'харків')
```

When there are two filters, the planner picks the index that it thinks cuts more rows. Here it's the category (9 businesses in it), and the city is checked on those 9 rows. The `lower(city)` index will be used when only the city is filtered, or when the city has fewer businesses than the category.

## Why everything is still Seq Scan with seq scan on

In the normal plans (without `enable_seqscan = off`) all three queries are still `Seq Scan`, before and after. That's not a mistake. The tables are tiny (12 appointments, 37 businesses, they fit in one or two pages), and reading one page is cheaper than going to the index first and then to the table. The planner counts the cost (`cost=...`) and picks the cheapest plan. With thousands of rows the index plans win, and the planner will switch to them by itself.

## Why the column order in a composite index matters

An index on `(business_id, start_time)` is sorted by business first, and inside each business by time, like a phone book sorted by last name and then first name. So it works for `business_id = X` and for `business_id = X AND start_time in a range`. But it doesn't help for `start_time` alone, the same way a phone book doesn't help to find everyone named "Ivan". The column with `=` goes first, the range or sort column goes second.

## Why foreign keys are not indexed automatically

PostgreSQL creates an index for the primary key and for unique constraints, but not for foreign keys. The FK only checks that the referenced row exists, and the index for that check is on the other table (its primary key). An index on the FK column is only needed for our own queries (`WHERE business_id = ...`) and for deleting the parent row, and Postgres leaves this decision to us. In our project EF Core creates these indexes by itself (`ix_appointments_business_id` and others), that's EF, not Postgres.

## The cost of indexes

Every index is a separate structure that has to be updated on every `INSERT`, `UPDATE` of the indexed columns, and `DELETE`. So more indexes = slower writes and more disk space. That's why we add indexes only for the queries that are called often (slots, my appointments, business list) and don't index every column.
