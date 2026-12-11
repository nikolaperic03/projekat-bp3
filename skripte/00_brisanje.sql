
DROP VIEW IF EXISTS uputzalaboratoriju;

DROP TABLE IF EXISTS
    sistematskipregled,
    zdravstvenikarton,
    izveštajstacionarneustanove,
    uputzastacionarnolečenje,
    vrstapregledalab,
    stavkalabpregleda,
    uputzalaboratoriju_uzorak,
    uputzalaboratoriju_osnovno,
    izvestajuzuputamb_part,
    uputzaambulantu_part,
    recept,
    stavkanaloga,
    nalogzainjekcije,
    izveštaj_istorija,
    izveštaj,
    kategorijazdrzaštite,
    odeljenje,
    specijalnost,
    lek,
    lekar,
    dijagnoza,
    osiguranik,
    zdravstvenaustanova
CASCADE;

DROP PROCEDURE IF EXISTS azuriraj_nacine_davanja_proc(text[]);

DROP FUNCTION IF EXISTS azuriraj_izvestaj_pre_update_fn();
DROP FUNCTION IF EXISTS azuriraj_izvestaj_stac_pre_update_fn();
DROP FUNCTION IF EXISTS fn_izvestaj_istorija();
DROP FUNCTION IF EXISTS fn_izvestaj_vreme_pre_update();
DROP FUNCTION IF EXISTS fn_uputlab_view_delete();
DROP FUNCTION IF EXISTS fn_uputlab_view_insert();
DROP FUNCTION IF EXISTS fn_uputlab_view_update();
DROP FUNCTION IF EXISTS kaskadna_izmena_dijagnoze_fn();
DROP FUNCTION IF EXISTS kaskadna_izmena_naloga_fn();
DROP FUNCTION IF EXISTS kaskadna_izmena_uputa_stac_fn();
DROP FUNCTION IF EXISTS kaskadna_izmena_ustanova_stac_fn();
DROP FUNCTION IF EXISTS popuni_naziv_dijagnoze_u_izvestaju_fn();
DROP FUNCTION IF EXISTS popuni_naziv_ustanove_u_izvestaju_stac_fn();
DROP FUNCTION IF EXISTS popuni_stavku_naloga_fn();
DROP FUNCTION IF EXISTS sistematski_delete_aktuelni_fn();
DROP FUNCTION IF EXISTS sistematski_insert_aktuelni_fn();
DROP FUNCTION IF EXISTS sistematski_zabrani_izmenu_aktuelnog_fn();
DROP FUNCTION IF EXISTS zabrani_izmenu_stavke_fn();
