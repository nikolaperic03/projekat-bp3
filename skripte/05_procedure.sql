

CREATE OR REPLACE PROCEDURE azuriraj_nacine_davanja_proc(p_dozvoljene_vrednosti text[])
LANGUAGE plpgsql
AS $$
DECLARE
    v_lista_sql TEXT;
BEGIN
    IF p_dozvoljene_vrednosti IS NULL OR array_length(p_dozvoljene_vrednosti, 1) IS NULL THEN
        RAISE EXCEPTION 'Niz dozvoljenih vrednosti ne može biti prazan.';
    END IF;

    SELECT string_agg(quote_literal(v), ', ')
    INTO v_lista_sql
    FROM unnest(p_dozvoljene_vrednosti) AS v;

    ALTER TABLE public.NalogZaInjekcije
        DROP CONSTRAINT IF EXISTS chk_nalog_nacin_davanja;

    EXECUTE format(
        'ALTER TABLE public.NalogZaInjekcije ADD CONSTRAINT chk_nalog_nacin_davanja CHECK ("načindavanja" IN (%s))',
        v_lista_sql
    );
END;
$$;

CALL azuriraj_nacine_davanja_proc(
    ARRAY['Intramuskularno', 'Intravenski', 'Supkutano', 'Intradermalno']
);
