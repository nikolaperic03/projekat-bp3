

-- 1) B-tree kompozitni indeks (jmbg, datumivreme DESC)   -> Index Scan
EXPLAIN (ANALYZE, BUFFERS)
SELECT *
FROM izveštaj
WHERE jmbg = '123123123'
  AND datumivreme >= '2025-02-01'
ORDER BY datumivreme DESC;

-- 2) HASH indeks nad recept.jmbg                         -> Bitmap Index Scan
EXPLAIN (ANALYZE, BUFFERS)
SELECT brojrecepta, datumizdavanja, šifraleka, količina, jmbg
FROM recept
WHERE jmbg = '123123123';

-- 3) GIN indeks nad jsonb (4a)                           -> Bitmap Index Scan
EXPLAIN (ANALYZE, BUFFERS)
SELECT i.brojprotokola, o.ime, o.prezime, i.nazivdijagnoze,
       i.dodatni_podaci ->> 'hitnost' AS hitnost
FROM izveštaj i
JOIN osiguranik o ON o.jmbg = i.jmbg
WHERE i.dodatni_podaci @> '{"hitnost": "visoka"}'::jsonb;

-- 4) B-tree nad izrazom (4a)                             -> Index Scan / Bitmap
EXPLAIN (ANALYZE, BUFFERS)
SELECT brojprotokola, datumivreme
FROM izveštaj
WHERE dodatni_podaci ->> 'hitnost' = 'visoka';

-- 5) Particionisanje: pretraga samo jedne particije (partition pruning)
EXPLAIN (ANALYZE, BUFFERS)
SELECT * FROM uputzaambulantu_part
WHERE datumizdavanja >= '2026-03-01' AND datumizdavanja < '2026-06-01';

-- 6) U koju particiju je upisan koji red
SELECT tableoid::regclass AS particija, iduputa, datumizdavanja, razlogupućivanja
FROM uputzaambulantu_part
ORDER BY iduputa;

-- 7) Temporalni upit (4b): stanje izveštaja u zadatom trenutku
EXPLAIN (ANALYZE, BUFFERS)
WITH referentni_trenutak AS (SELECT now() AS t)
SELECT 'ISTORIJA' AS izvor_stanja, h.brojprotokola, h.opis, h.vazi_od, h.vazi_do
FROM izveštaj_istorija h CROSS JOIN referentni_trenutak r
WHERE h.brojprotokola = 1 AND h.vazi_od <= r.t AND r.t < h.vazi_do
UNION ALL
SELECT 'AKTUELNO', i.brojprotokola, i.opis, i.vazi_od, i.vazi_do
FROM izveštaj i CROSS JOIN referentni_trenutak r
WHERE i.brojprotokola = 1 AND i.vazi_od <= r.t AND i.vazi_do IS NULL;
