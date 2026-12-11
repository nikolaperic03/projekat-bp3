
-- INDEKSI


CREATE INDEX idx_izvestaj_jmbg_datum_desc
    ON izveštaj USING btree (jmbg, datumivreme DESC);

CREATE INDEX idx_recept_jmbg_hash
    ON recept USING hash (jmbg);

CREATE INDEX idx_izvestaj_jsonb_hitnost_text
    ON izveštaj USING btree ((dodatni_podaci ->> 'hitnost'));

CREATE INDEX idx_izvestaj_dodatni_podaci_gin
    ON izveštaj USING gin (dodatni_podaci jsonb_path_ops);

CREATE INDEX idx_izvestaj_istorija_protokol_vreme
    ON izveštaj_istorija USING btree (brojprotokola, vazi_od, vazi_do);
