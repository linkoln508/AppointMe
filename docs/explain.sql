-- EXPLAIN для трёх главных запросов (до и после индексов)
-- запуск: см. docs/indexes.md

-- свежая статистика для планировщика
ANALYZE appointments;
ANALYZE businesses;

-- берём реальные id из базы
SELECT id AS biz FROM businesses WHERE is_active ORDER BY name LIMIT 1 \gset
SELECT customer_id AS cust FROM appointments LIMIT 1 \gset

\echo '===== 1. Slots: busy appointments of one business for one day ====='
EXPLAIN ANALYZE
SELECT a.start_time, a.end_time
FROM appointments a
WHERE a.business_id = :'biz'
  AND a.status <> 'Cancelled'
  AND a.start_time >= '2026-12-20' AND a.start_time < '2026-12-21';

\echo '===== 2. My appointments (upcoming) ====='
EXPLAIN ANALYZE
SELECT a.id, b.name, s.name, s.price, a.start_time, a.end_time, a.status
FROM appointments a
JOIN businesses b ON a.business_id = b.id
JOIN services s ON a.service_id = s.id
WHERE a.customer_id = :'cust'
  AND a.start_time >= now()
ORDER BY a.start_time, a.id
LIMIT 100;

\echo '===== 3. Business list: city + category, sorted by name ====='
EXPLAIN ANALYZE
SELECT b.id, b.name, b.city, b.address
FROM businesses b
WHERE b.is_active
  AND lower(b.city) = lower('Харків')
  AND b.category_id = 1
ORDER BY b.name, b.id
LIMIT 10;

\echo '===== Same queries with seq scan turned off (to see the indexes) ====='
SET enable_seqscan = off;

\echo '----- 1. Slots -----'
EXPLAIN ANALYZE
SELECT a.start_time, a.end_time
FROM appointments a
WHERE a.business_id = :'biz'
  AND a.status <> 'Cancelled'
  AND a.start_time >= '2026-12-20' AND a.start_time < '2026-12-21';

\echo '----- 2. My appointments -----'
EXPLAIN ANALYZE
SELECT a.id, a.start_time
FROM appointments a
WHERE a.customer_id = :'cust'
  AND a.start_time >= now()
ORDER BY a.start_time, a.id
LIMIT 100;

\echo '----- 3. Business list -----'
EXPLAIN ANALYZE
SELECT b.id, b.name, b.city, b.address
FROM businesses b
WHERE b.is_active
  AND lower(b.city) = lower('Харків')
  AND b.category_id = 1
ORDER BY b.name, b.id
LIMIT 10;

RESET enable_seqscan;
