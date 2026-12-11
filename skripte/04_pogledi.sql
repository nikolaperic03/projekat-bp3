
CREATE OR REPLACE VIEW uputzalaboratoriju AS
SELECT
    o.iduputa,
    o.datumizdavanja,
    u.datumivremeuzimanjamaterijala,
    o.brojlicence,
    u."Šifradijagnoze",
    o.izustanove,
    o.zaustanovu,
    o.jmbg
FROM uputzalaboratoriju_osnovno o
JOIN uputzalaboratoriju_uzorak  u ON u.iduputa = o.iduputa;



CREATE OR REPLACE FUNCTION fn_uputlab_view_insert()
RETURNS trigger
LANGUAGE plpgsql
AS $$
BEGIN
    INSERT INTO public.UputZaLaboratoriju_uzorak (
        IdUputa,
        DatumIVremeUzimanjaMaterijala,
        ŠifraDijagnoze
    ) VALUES (
        NEW.IdUputa,
        NEW.DatumIVremeUzimanjaMaterijala,
        NEW.ŠifraDijagnoze
    );

    INSERT INTO public.UputZaLaboratoriju_osnovno (
        IdUputa,
        DatumIzdavanja,
        JMBG,
        BrojLicence,
        IzUstanove,
        ZaUstanovu
    ) VALUES (
        NEW.IdUputa,
        NEW.DatumIzdavanja,
        NEW.JMBG,
        NEW.BrojLicence,
        NEW.IzUstanove,
        NEW.ZaUstanovu
    );

    RETURN NEW;
END;
$$;

CREATE TRIGGER trg_uputlab_view_insert
INSTEAD OF INSERT ON uputzalaboratoriju
FOR EACH ROW
EXECUTE FUNCTION fn_uputlab_view_insert();

CREATE OR REPLACE FUNCTION fn_uputlab_view_update()
RETURNS trigger
LANGUAGE plpgsql
AS $$
BEGIN
    UPDATE public.UputZaLaboratoriju_uzorak
    SET
        DatumIVremeUzimanjaMaterijala = NEW.DatumIVremeUzimanjaMaterijala,
        ŠifraDijagnoze = NEW.ŠifraDijagnoze
    WHERE IdUputa = OLD.IdUputa;

    UPDATE public.UputZaLaboratoriju_osnovno
    SET
        DatumIzdavanja = NEW.DatumIzdavanja,
        JMBG = NEW.JMBG,
        BrojLicence = NEW.BrojLicence,
        IzUstanove = NEW.IzUstanove,
        ZaUstanovu = NEW.ZaUstanovu
    WHERE IdUputa = OLD.IdUputa;

    RETURN NEW;
END;
$$;

CREATE TRIGGER trg_uputlab_view_update
INSTEAD OF UPDATE ON uputzalaboratoriju
FOR EACH ROW
EXECUTE FUNCTION fn_uputlab_view_update();

CREATE OR REPLACE FUNCTION fn_uputlab_view_delete()
RETURNS trigger
LANGUAGE plpgsql
AS $$
BEGIN
    DELETE FROM public.UputZaLaboratoriju_osnovno
    WHERE IdUputa = OLD.IdUputa;

    DELETE FROM public.UputZaLaboratoriju_uzorak
    WHERE IdUputa = OLD.IdUputa;

    RETURN OLD;
END;
$$;

CREATE TRIGGER trg_uputlab_view_delete
INSTEAD OF DELETE ON uputzalaboratoriju
FOR EACH ROW
EXECUTE FUNCTION fn_uputlab_view_delete();

