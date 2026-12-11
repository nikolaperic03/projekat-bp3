
-- ---------------------------------------------------------------------
-- StavkaNaloga <- NalogZaInjekcije
-- ---------------------------------------------------------------------

CREATE OR REPLACE FUNCTION popuni_stavku_naloga_fn()
RETURNS trigger
LANGUAGE plpgsql
AS $$
BEGIN
    SELECT DatumNaloga, MestoDavanja
    INTO NEW.DatumNaloga, NEW.MestoDavanja
    FROM NalogZaInjekcije
    WHERE IDNaloga = NEW.IdNaloga;

    RETURN NEW;
END;
$$;

CREATE TRIGGER trg_before_insert_stavka_naloga
BEFORE INSERT ON stavkanaloga
FOR EACH ROW
EXECUTE FUNCTION popuni_stavku_naloga_fn();

CREATE OR REPLACE FUNCTION zabrani_izmenu_stavke_fn()
RETURNS trigger
LANGUAGE plpgsql
AS $$
BEGIN
    IF pg_trigger_depth() > 1 THEN
        RETURN NEW;
    END IF;

    IF OLD.IdNaloga IS DISTINCT FROM NEW.IdNaloga THEN
        RAISE EXCEPTION 'Nije dozvoljeno menjati IdNaloga u stavci!';
    END IF;
    
    IF OLD.DatumNaloga IS DISTINCT FROM NEW.DatumNaloga THEN
        RAISE EXCEPTION 'Nije dozvoljeno direktno menjati DatumNaloga u stavci!';
    END IF;
    
    IF OLD.MestoDavanja IS DISTINCT FROM NEW.MestoDavanja THEN
        RAISE EXCEPTION 'Nije dozvoljeno direktno menjati MestoDavanja u stavci!';
    END IF;

    RETURN NEW;
END;
$$;

CREATE TRIGGER trg_before_update_stavka_naloga
BEFORE UPDATE ON stavkanaloga
FOR EACH ROW
EXECUTE FUNCTION zabrani_izmenu_stavke_fn();

CREATE OR REPLACE FUNCTION kaskadna_izmena_naloga_fn()
RETURNS trigger
LANGUAGE plpgsql
AS $$
BEGIN

    IF OLD.DatumNaloga IS DISTINCT FROM NEW.DatumNaloga THEN
        UPDATE StavkaNaloga
        SET DatumNaloga = NEW.DatumNaloga
        WHERE IdNaloga = NEW.IDNaloga;
    END IF;

    IF OLD.MestoDavanja IS DISTINCT FROM NEW.MestoDavanja THEN
        UPDATE StavkaNaloga
        SET MestoDavanja = NEW.MestoDavanja
        WHERE IdNaloga = NEW.IDNaloga;
    END IF;


    RETURN NEW;
END;
$$;

CREATE TRIGGER trg_after_update_nalog_za_injekcije
AFTER UPDATE ON nalogzainjekcije
FOR EACH ROW
EXECUTE FUNCTION kaskadna_izmena_naloga_fn();

-- ---------------------------------------------------------------------
-- Izveštaj <- Dijagnoza
-- ---------------------------------------------------------------------

CREATE OR REPLACE FUNCTION popuni_naziv_dijagnoze_u_izvestaju_fn()
RETURNS trigger
LANGUAGE plpgsql
AS $$
BEGIN
    SELECT Naziv
    INTO NEW.NazivDijagnoze
    FROM Dijagnoza
    WHERE Šifra = NEW.ŠifraDijagnoze;

    RETURN NEW;
END;
$$;

CREATE TRIGGER trg_before_insert_izvestaj
BEFORE INSERT ON izveštaj
FOR EACH ROW
EXECUTE FUNCTION popuni_naziv_dijagnoze_u_izvestaju_fn();

CREATE OR REPLACE FUNCTION azuriraj_izvestaj_pre_update_fn()
RETURNS trigger
LANGUAGE plpgsql
AS $$
BEGIN
    IF pg_trigger_depth() > 1 THEN
        RETURN NEW;
    END IF;

    IF OLD.NazivDijagnoze IS DISTINCT FROM NEW.NazivDijagnoze THEN
        RAISE EXCEPTION 'Zabranjeno je direktno ručno ažuriranje naziva dijagnoze u izveštaju!';
    END IF;

    IF OLD.ŠifraDijagnoze IS DISTINCT FROM NEW.ŠifraDijagnoze THEN
        SELECT Naziv
        INTO NEW.NazivDijagnoze
        FROM Dijagnoza
        WHERE Šifra = NEW.ŠifraDijagnoze;
    END IF;

    RETURN NEW;
END;
$$;

CREATE TRIGGER trg_before_update_izvestaj
BEFORE UPDATE ON izveštaj
FOR EACH ROW
EXECUTE FUNCTION azuriraj_izvestaj_pre_update_fn();

CREATE OR REPLACE FUNCTION kaskadna_izmena_dijagnoze_fn()
RETURNS trigger
LANGUAGE plpgsql
AS $$
BEGIN
    IF OLD.Naziv IS DISTINCT FROM NEW.Naziv THEN

        UPDATE Izveštaj
        SET NazivDijagnoze = NEW.Naziv
        WHERE ŠifraDijagnoze = NEW.Šifra;

    END IF;

    RETURN NEW;
END;
$$;

CREATE TRIGGER trg_after_update_dijagnoza
AFTER UPDATE ON dijagnoza
FOR EACH ROW
EXECUTE FUNCTION kaskadna_izmena_dijagnoze_fn();

-- ---------------------------------------------------------------------
-- IzveštajStacionarneUstanove <- UputZaStacionarnoLečenje <- ZdravstvenaUstanova
-- ---------------------------------------------------------------------

CREATE OR REPLACE FUNCTION popuni_naziv_ustanove_u_izvestaju_stac_fn()
RETURNS trigger
LANGUAGE plpgsql
AS $$
BEGIN
    SELECT zu.Naziv
    INTO NEW.NazivUstanove
    FROM UputZaStacionarnoLečenje u
    JOIN ZdravstvenaUstanova zu ON u.ZaUstanovu = zu.IdUstanove 
    WHERE u.IdUputa = NEW.IdUputa;

    RETURN NEW;
END;
$$;

CREATE TRIGGER trg_before_insert_izvestaj_stac
BEFORE INSERT ON izveštajstacionarneustanove
FOR EACH ROW
EXECUTE FUNCTION popuni_naziv_ustanove_u_izvestaju_stac_fn();

CREATE OR REPLACE FUNCTION azuriraj_izvestaj_stac_pre_update_fn()
RETURNS trigger
LANGUAGE plpgsql
AS $$
BEGIN
    IF pg_trigger_depth() > 1 THEN
        RETURN NEW;
    END IF;

    IF OLD.NazivUstanove IS DISTINCT FROM NEW.NazivUstanove THEN
        RAISE EXCEPTION 'Zabranjeno je direktno ručno ažuriranje naziva ustanove u izveštaju stacionarne ustanove!';
    END IF;

    IF OLD.IdUputa IS DISTINCT FROM NEW.IdUputa THEN
        SELECT zu.Naziv
        INTO NEW.NazivUstanove
        FROM UputZaStacionarnoLečenje u
        JOIN ZdravstvenaUstanova zu ON u.ZaUstanovu = zu.IdUstanove
        WHERE u.IdUputa = NEW.IdUputa;
    END IF;

    RETURN NEW;
END;
$$;

CREATE TRIGGER trg_before_update_izvestaj_stac
BEFORE UPDATE ON izveštajstacionarneustanove
FOR EACH ROW
EXECUTE FUNCTION azuriraj_izvestaj_stac_pre_update_fn();

CREATE OR REPLACE FUNCTION kaskadna_izmena_uputa_stac_fn()
RETURNS trigger
LANGUAGE plpgsql
AS $$
DECLARE
    novi_naziv VARCHAR;
BEGIN
    IF OLD.ZaUstanovu IS DISTINCT FROM NEW.ZaUstanovu THEN

        SELECT Naziv INTO novi_naziv FROM ZdravstvenaUstanova WHERE IdUstanove = NEW.ZaUstanovu;

        UPDATE IzveštajStacionarneUstanove
        SET NazivUstanove = novi_naziv
        WHERE IdUputa = NEW.IdUputa;

    END IF;

    RETURN NEW;
END;
$$;

CREATE TRIGGER trg_after_update_uput_stac
AFTER UPDATE ON uputzastacionarnolečenje
FOR EACH ROW
EXECUTE FUNCTION kaskadna_izmena_uputa_stac_fn();

CREATE OR REPLACE FUNCTION kaskadna_izmena_ustanova_stac_fn()
RETURNS trigger
LANGUAGE plpgsql
AS $$
BEGIN
    IF OLD.Naziv IS DISTINCT FROM NEW.Naziv THEN

        UPDATE IzveštajStacionarneUstanove isu
        SET NazivUstanove = NEW.Naziv
        FROM UputZaStacionarnoLečenje u
        WHERE isu.IdUputa = u.IdUputa AND u.ZaUstanovu = NEW.IdUstanove;

    END IF;

    RETURN NEW;
END;
$$;

CREATE TRIGGER trg_after_update_ustanova_stac
AFTER UPDATE ON zdravstvenaustanova
FOR EACH ROW
EXECUTE FUNCTION kaskadna_izmena_ustanova_stac_fn();

-- ---------------------------------------------------------------------
-- SistematskiPregled JeAkuelan
-- ---------------------------------------------------------------------

CREATE OR REPLACE FUNCTION sistematski_insert_aktuelni_fn()
RETURNS trigger
LANGUAGE plpgsql
AS $$
BEGIN
    -- Ukloni sa starog
    UPDATE public.SistematskiPregled
    SET "JeAktuelan" = FALSE
    WHERE "brojkartona" = NEW."brojkartona"
      AND NOT (
          "brojkartona" = NEW."brojkartona"
          AND "rednibroj" = NEW."rednibroj"
      )
      AND "JeAktuelan" IS TRUE;

    -- dodaj na novi
    UPDATE public.SistematskiPregled
    SET "JeAktuelan" = TRUE
    WHERE "brojkartona" = NEW."brojkartona"
      AND "rednibroj" = NEW."rednibroj"
      AND "JeAktuelan" IS DISTINCT FROM TRUE;

    RETURN NEW;
END;
$$;

CREATE TRIGGER trg_sistematski_ins_aktuelni
AFTER INSERT ON sistematskipregled
FOR EACH ROW
EXECUTE FUNCTION sistematski_insert_aktuelni_fn();

CREATE OR REPLACE FUNCTION sistematski_zabrani_izmenu_aktuelnog_fn()
RETURNS trigger
LANGUAGE plpgsql
AS $$
BEGIN

    IF pg_trigger_depth() > 1 THEN
        RETURN NEW;
    END IF;

    IF OLD."JeAktuelan" IS DISTINCT FROM NEW."JeAktuelan" THEN
        RAISE EXCEPTION 'Nije dozvoljeno direktno menjati vrednost atributa JeAktuelan!';
    END IF;

    RETURN NEW;
END;
$$;

CREATE TRIGGER trg_sistematski_upd_zabrana_aktuelnog
BEFORE UPDATE ON sistematskipregled
FOR EACH ROW
EXECUTE FUNCTION sistematski_zabrani_izmenu_aktuelnog_fn();

CREATE OR REPLACE FUNCTION sistematski_delete_aktuelni_fn()
RETURNS trigger
LANGUAGE plpgsql
AS $$
BEGIN
    UPDATE public.SistematskiPregled
    SET "JeAktuelan" = TRUE
    WHERE ("brojkartona", "rednibroj") = (
        SELECT sp."brojkartona", sp."rednibroj"
        FROM public.SistematskiPregled sp
        WHERE sp."brojkartona" = OLD."brojkartona"
        ORDER BY sp."datumpregleda" DESC, sp."datumpregleda" DESC
        LIMIT 1
    );

    RETURN OLD;
END;
$$;

CREATE TRIGGER trg_sistematski_del_aktuelni
AFTER DELETE ON sistematskipregled
FOR EACH ROW
WHEN (OLD."JeAktuelan" IS TRUE)
EXECUTE FUNCTION sistematski_delete_aktuelni_fn();

-- ---------------------------------------------------------------------
-- Izvestaj istorija
-- ---------------------------------------------------------------------

CREATE OR REPLACE FUNCTION fn_izvestaj_vreme_pre_update()
RETURNS trigger
LANGUAGE plpgsql
AS $$
BEGIN
    IF pg_trigger_depth() > 1 THEN
        RETURN NEW;
    END IF;

	NEW.vazi_od := statement_timestamp();
	NEW.vazi_do := NULL;
    RETURN NEW;
END;
$$;

CREATE TRIGGER trg_izvestaj_vreme_pre_update
BEFORE UPDATE ON izveštaj
FOR EACH ROW
EXECUTE FUNCTION fn_izvestaj_vreme_pre_update();

CREATE OR REPLACE FUNCTION fn_izvestaj_istorija()
RETURNS trigger
LANGUAGE plpgsql
AS $$
DECLARE
    v_trenutak timestamptz := statement_timestamp();
BEGIN
    IF pg_trigger_depth() > 1 THEN
        RETURN COALESCE(NEW, OLD);
    END IF;

    INSERT INTO public."izveštaj_istorija" (
        "brojprotokola",
        "datumivreme",
        "jmbg",
        "šifradijagnoze",
        "nazivdijagnoze",
        "opis",
        dodatni_podaci,
        vazi_od,
        vazi_do,
        tip_dogadjaja,
        zabelezeno_u
    )
    VALUES (
        OLD."brojprotokola",
        OLD."datumivreme",
        OLD."jmbg",
        OLD."Šifradijagnoze",
        OLD."nazivdijagnoze",
        OLD."opis",
        OLD.dodatni_podaci,
        OLD.vazi_od,
        v_trenutak,
        TG_OP,
        v_trenutak
    );

    RETURN COALESCE(NEW, OLD);
END;
$$;

CREATE TRIGGER trg_izvestaj_istorija
AFTER DELETE OR UPDATE ON izveštaj
FOR EACH ROW
EXECUTE FUNCTION fn_izvestaj_istorija();

