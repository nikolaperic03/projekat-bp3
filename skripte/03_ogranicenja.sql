ALTER TABLE dijagnoza
    ADD CONSTRAINT dijagnoza_pkey PRIMARY KEY ("Šifra");

ALTER TABLE izvestajuzuputamb_part
    ADD CONSTRAINT izvestajuzuputamb_part_pkey PRIMARY KEY (brojevidencije);

ALTER TABLE izveštaj_istorija
    ADD CONSTRAINT izveštaj_istorija_pkey PRIMARY KEY (istorija_id);

ALTER TABLE izveštaj
    ADD CONSTRAINT izveštaj_pkey PRIMARY KEY (brojprotokola);

ALTER TABLE izveštajstacionarneustanove
    ADD CONSTRAINT izveštajstacionarneustanove_pkey PRIMARY KEY (brojevidencije);

ALTER TABLE kategorijazdrzaštite
    ADD CONSTRAINT kategorijazdrzaštite_pkey PRIMARY KEY (idkategorija);

ALTER TABLE lek
    ADD CONSTRAINT lek_pkey PRIMARY KEY ("Šifraleka");

ALTER TABLE lekar
    ADD CONSTRAINT lekar_pkey PRIMARY KEY (brojlicence);

ALTER TABLE nalogzainjekcije
    ADD CONSTRAINT nalogzainjekcije_pkey PRIMARY KEY (idnaloga);

ALTER TABLE odeljenje
    ADD CONSTRAINT odeljenje_pkey PRIMARY KEY (idodeljenja);

ALTER TABLE osiguranik
    ADD CONSTRAINT osiguranik_pkey PRIMARY KEY (jmbg);

ALTER TABLE recept
    ADD CONSTRAINT recept_pkey PRIMARY KEY (brojrecepta);

ALTER TABLE sistematskipregled
    ADD CONSTRAINT sistematskipregled_pkey PRIMARY KEY (brojkartona, rednibroj);

ALTER TABLE specijalnost
    ADD CONSTRAINT specijalnost_pkey PRIMARY KEY (idspecijalnost);

ALTER TABLE stavkalabpregleda
    ADD CONSTRAINT stavkalabpregleda_pkey PRIMARY KEY (iduputa, rednibroj);

ALTER TABLE stavkanaloga
    ADD CONSTRAINT stavkanaloga_pkey PRIMARY KEY (idnaloga, rednibroj);

ALTER TABLE uputzaambulantu_part
    ADD CONSTRAINT uputzaambulantu_part_pkey PRIMARY KEY (iduputa, datumizdavanja);

ALTER TABLE uputzalaboratoriju_osnovno
    ADD CONSTRAINT uputzalaboratoriju_osnovno_pkey PRIMARY KEY (iduputa);

ALTER TABLE uputzalaboratoriju_uzorak
    ADD CONSTRAINT uputzalaboratoriju_uzorak_pkey PRIMARY KEY (iduputa);

ALTER TABLE uputzastacionarnolečenje
    ADD CONSTRAINT uputzastacionarnolečenje_pkey PRIMARY KEY (iduputa);

ALTER TABLE vrstapregledalab
    ADD CONSTRAINT vrstapregledalab_pkey PRIMARY KEY (idvrstepregleda);

ALTER TABLE zdravstvenaustanova
    ADD CONSTRAINT zdravstvenaustanova_pkey PRIMARY KEY (idustanove);

ALTER TABLE zdravstvenikarton
    ADD CONSTRAINT zdravstvenikarton_pkey PRIMARY KEY (brojkartona);


ALTER TABLE osiguranik
    ADD CONSTRAINT osiguranik_lbo_key UNIQUE (lbo);


ALTER TABLE nalogzainjekcije
    ADD CONSTRAINT chk_mesto_davanja_nalog
    CHECK (mestodavanja IN ('U stanu osiguranika', 'U zdravstvenoj ustanovi'));

ALTER TABLE stavkanaloga
    ADD CONSTRAINT chk_mesto_davanja_stavka
    CHECK (mestodavanja IN ('U stanu osiguranika', 'U zdravstvenoj ustanovi'));

ALTER TABLE izveštaj_istorija
    ADD CONSTRAINT izveštaj_istorija_tip_dogadjaja_check
    CHECK (tip_dogadjaja IN ('UPDATE', 'DELETE'));

ALTER TABLE osiguranik
    ADD CONSTRAINT osiguranik_bračnistatus_check
    CHECK (bračnistatus IN ('Oženjen', 'Razveden', 'Udovac', 'Neoženjen'));

-- FK
ALTER TABLE izvestajuzuputamb_part
    ADD CONSTRAINT fk_izvestaj_uputamb FOREIGN KEY (iduputa, datumizdavanja) REFERENCES uputzaambulantu_part(iduputa, datumizdavanja);

ALTER TABLE recept
    ADD CONSTRAINT fk_recept_dijagnoza FOREIGN KEY (šifradijagnoze) REFERENCES dijagnoza("Šifra");

ALTER TABLE recept
    ADD CONSTRAINT fk_recept_lek FOREIGN KEY (šifraleka) REFERENCES lek("Šifraleka");

ALTER TABLE recept
    ADD CONSTRAINT fk_recept_lekar FOREIGN KEY (brojlicence) REFERENCES lekar(brojlicence);

ALTER TABLE recept
    ADD CONSTRAINT fk_recept_osiguranik FOREIGN KEY (jmbg) REFERENCES osiguranik(jmbg);

ALTER TABLE stavkalabpregleda
    ADD CONSTRAINT fk_stavkalab_uput FOREIGN KEY (iduputa) REFERENCES uputzalaboratoriju_osnovno(iduputa);

ALTER TABLE stavkalabpregleda
    ADD CONSTRAINT fk_stavkalab_vrsta FOREIGN KEY (idvrstepregleda) REFERENCES vrstapregledalab(idvrstepregleda);

ALTER TABLE uputzaambulantu_part
    ADD CONSTRAINT fk_uputamb_iz_ustanove FOREIGN KEY (izustanove) REFERENCES zdravstvenaustanova(idustanove);

ALTER TABLE uputzaambulantu_part
    ADD CONSTRAINT fk_uputamb_lekar FOREIGN KEY (brojlicence) REFERENCES lekar(brojlicence);

ALTER TABLE uputzaambulantu_part
    ADD CONSTRAINT fk_uputamb_osiguranik FOREIGN KEY (jmbg) REFERENCES osiguranik(jmbg);

ALTER TABLE uputzaambulantu_part
    ADD CONSTRAINT fk_uputamb_specijalnost FOREIGN KEY (idspecijalnost) REFERENCES specijalnost(idspecijalnost);

ALTER TABLE uputzaambulantu_part
    ADD CONSTRAINT fk_uputamb_za_ustanovu FOREIGN KEY (zaustanovu) REFERENCES zdravstvenaustanova(idustanove);

ALTER TABLE uputzalaboratoriju_osnovno
    ADD CONSTRAINT fk_uputlab_osn_iz_ustanove FOREIGN KEY (izustanove) REFERENCES zdravstvenaustanova(idustanove);

ALTER TABLE uputzalaboratoriju_osnovno
    ADD CONSTRAINT fk_uputlab_osn_lekar FOREIGN KEY (brojlicence) REFERENCES lekar(brojlicence);

ALTER TABLE uputzalaboratoriju_osnovno
    ADD CONSTRAINT fk_uputlab_osn_osiguranik FOREIGN KEY (jmbg) REFERENCES osiguranik(jmbg);

ALTER TABLE uputzalaboratoriju_osnovno
    ADD CONSTRAINT fk_uputlab_osn_uzorak FOREIGN KEY (iduputa) REFERENCES uputzalaboratoriju_uzorak(iduputa);

ALTER TABLE uputzalaboratoriju_osnovno
    ADD CONSTRAINT fk_uputlab_osn_za_ustanovu FOREIGN KEY (zaustanovu) REFERENCES zdravstvenaustanova(idustanove);

ALTER TABLE uputzalaboratoriju_uzorak
    ADD CONSTRAINT fk_uputlab_uzorak_dijagnoza FOREIGN KEY ("Šifradijagnoze") REFERENCES dijagnoza("Šifra");

ALTER TABLE izveštaj
    ADD CONSTRAINT izveštaj_brojlicence_fkey FOREIGN KEY (brojlicence) REFERENCES lekar(brojlicence);

ALTER TABLE izveštaj
    ADD CONSTRAINT izveštaj_idustanove_fkey FOREIGN KEY (idustanove) REFERENCES zdravstvenaustanova(idustanove);

ALTER TABLE izveštaj
    ADD CONSTRAINT izveštaj_jmbg_fkey FOREIGN KEY (jmbg) REFERENCES osiguranik(jmbg);

ALTER TABLE izveštaj
    ADD CONSTRAINT "izveštaj_Šifradijagnoze_fkey" FOREIGN KEY ("Šifradijagnoze") REFERENCES dijagnoza("Šifra");

ALTER TABLE izveštajstacionarneustanove
    ADD CONSTRAINT izveštajstacionarneustanove_iduputa_fkey FOREIGN KEY (iduputa) REFERENCES uputzastacionarnolečenje(iduputa);

ALTER TABLE nalogzainjekcije
    ADD CONSTRAINT nalogzainjekcije_brojlicence_fkey FOREIGN KEY (brojlicence) REFERENCES lekar(brojlicence);

ALTER TABLE nalogzainjekcije
    ADD CONSTRAINT nalogzainjekcije_idustanove_fkey FOREIGN KEY (idustanove) REFERENCES zdravstvenaustanova(idustanove);

ALTER TABLE nalogzainjekcije
    ADD CONSTRAINT nalogzainjekcije_jmbg_fkey FOREIGN KEY (jmbg) REFERENCES osiguranik(jmbg);

ALTER TABLE sistematskipregled
    ADD CONSTRAINT sistematskipregled_brojkartona_fkey FOREIGN KEY (brojkartona) REFERENCES zdravstvenikarton(brojkartona);

ALTER TABLE stavkanaloga
    ADD CONSTRAINT stavkanaloga_idnaloga_fkey FOREIGN KEY (idnaloga) REFERENCES nalogzainjekcije(idnaloga);

ALTER TABLE uputzastacionarnolečenje
    ADD CONSTRAINT uputzastacionarnolečenje_brojlicence_fkey FOREIGN KEY (brojlicence) REFERENCES lekar(brojlicence);

ALTER TABLE uputzastacionarnolečenje
    ADD CONSTRAINT uputzastacionarnolečenje_dijagnoza_fkey FOREIGN KEY (dijagnoza) REFERENCES dijagnoza("Šifra");

ALTER TABLE uputzastacionarnolečenje
    ADD CONSTRAINT uputzastacionarnolečenje_idodeljenja_fkey FOREIGN KEY (idodeljenja) REFERENCES odeljenje(idodeljenja);

ALTER TABLE uputzastacionarnolečenje
    ADD CONSTRAINT uputzastacionarnolečenje_izustanove_fkey FOREIGN KEY (izustanove) REFERENCES zdravstvenaustanova(idustanove);

ALTER TABLE uputzastacionarnolečenje
    ADD CONSTRAINT uputzastacionarnolečenje_jmbg_fkey FOREIGN KEY (jmbg) REFERENCES osiguranik(jmbg);

ALTER TABLE uputzastacionarnolečenje
    ADD CONSTRAINT uputzastacionarnolečenje_zaustanovu_fkey FOREIGN KEY (zaustanovu) REFERENCES zdravstvenaustanova(idustanove);

ALTER TABLE zdravstvenikarton
    ADD CONSTRAINT zdravstvenikarton_brojlicence_fkey FOREIGN KEY (brojlicence) REFERENCES lekar(brojlicence);

ALTER TABLE zdravstvenikarton
    ADD CONSTRAINT zdravstvenikarton_idkategorija_fkey FOREIGN KEY (idkategorija) REFERENCES kategorijazdrzaštite(idkategorija);

ALTER TABLE zdravstvenikarton
    ADD CONSTRAINT zdravstvenikarton_jmbg_fkey FOREIGN KEY (jmbg) REFERENCES osiguranik(jmbg);
