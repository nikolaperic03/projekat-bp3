using System.Globalization;
using System.Text;
using Npgsql;

namespace Bp3Aplikacija
{
    internal class Program
    {
        private const string ConnectionString =
            "Host=localhost;Port=5432;Database=zs;Username=postgres;Password=nikola;";

        private static readonly Dictionary<string, string> ObjektiBaze = new(StringComparer.OrdinalIgnoreCase)
        {
            ["1"] = "izveštaj",
            ["izvestaj"] = "izveštaj",
            ["izveštaj"] = "izveštaj",

            ["2"] = "izveštaj_istorija",
            ["istorija"] = "izveštaj_istorija",
            ["izvestaj_istorija"] = "izveštaj_istorija",
            ["izveštaj_istorija"] = "izveštaj_istorija",

            ["3"] = "dijagnoza",
            ["dijagnoza"] = "dijagnoza",

            ["4"] = "nalogzainjekcije",
            ["nalogzainjekcije"] = "nalogzainjekcije",

            ["5"] = "stavkanaloga",
            ["stavkanaloga"] = "stavkanaloga",

            ["6"] = "zdravstvenaustanova",
            ["zdravstvenaustanova"] = "zdravstvenaustanova",

            ["7"] = "uputzastacionarnolečenje",
            ["uputzastacionarnolecenje"] = "uputzastacionarnolečenje",
            ["uputzastacionarnolečenje"] = "uputzastacionarnolečenje",

            ["8"] = "izveštajstacionarneustanove",
            ["izvestajstacionarneustanove"] = "izveštajstacionarneustanove",
            ["izveštajstacionarneustanove"] = "izveštajstacionarneustanove",

            ["9"] = "uputzaambulantu_part",
            ["uputzaambulantu_part"] = "uputzaambulantu_part",

            ["10"] = "uputzalaboratoriju",
            ["uputzalaboratoriju"] = "uputzalaboriju",

            ["11"] = "sistematskipregled",
            ["sistematskipregled"] = "sistematskipregled",

            ["12"] = "osiguranik",
            ["osiguranik"] = "osiguranik",

            ["13"] = "lekar",
            ["lekar"] = "lekar",

            ["14"] = "zdravstvenikarton",
            ["zdravstvenikarton"] = "zdravstvenikarton",

            ["15"] = "specijalnost",
            ["specijalnost"] = "specijalnost",

            ["16"] = "odeljenje",
            ["odeljenje"] = "odeljenje"
        };

        static void Main(string[] args)
        {
            Console.InputEncoding = Encoding.UTF8;
            Console.OutputEncoding = Encoding.UTF8;

            while (true)
            {
                Console.WriteLine("\n================================");
                Console.WriteLine("1. Prikaz tabele ili pogleda");
                Console.WriteLine("2. Unos u tabelu ili pogled");
                Console.WriteLine("3. Izmena u tabeli ili pogledu");
                Console.WriteLine("4. Brisanje iz tabele ili pogleda");
                Console.WriteLine("5. Poziv procedure azuriraj_nacine_davanja_proc");
                Console.WriteLine("6. Deo 4a - Hibridni upit json");
                Console.WriteLine("7. Deo 4b - Temporalna baza");
                Console.WriteLine("0. Izlaz");
                Console.Write("Izbor: ");

                string? izbor = Console.ReadLine()?.Trim();
                if (izbor == "0") break;

                try
                {
                    switch (izbor)
                    {
                        case "1":
                            PrikaziObjekat();
                            break;
                        case "2":
                            UnesiUObjekat();
                            break;
                        case "3":
                            IzmeniUObjektu();
                            break;
                        case "4":
                            ObrisiIzObjekta();
                            break;
                        case "5":
                            PozoviProceduruNacinaDavanja();
                            break;
                        case "6":
                            HibridniUpit4a();
                            break;
                        case "7":
                            TemporalniUpiti4b();
                            break;
                        default:
                            Console.WriteLine("Nepoznat izbor.");
                            break;
                    }
                }
                catch (PostgresException pgEx)
                {
                    Console.WriteLine($"\n[GRESKA SUBP - {pgEx.SqlState}]: {pgEx.MessageText}");
                    if (!string.IsNullOrWhiteSpace(pgEx.Detail))
                        Console.WriteLine($"Detalj: {pgEx.Detail}");
                    if (!string.IsNullOrWhiteSpace(pgEx.Hint))
                        Console.WriteLine($"Savet: {pgEx.Hint}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\n[GRESKA]: {ex.Message}");
                }
            }
        }

        private static string? IzaberiObjekat(bool samoOperativni = false)
        {
            Console.WriteLine("\nDostupni objekt:");
            Console.WriteLine("  1. izveštaj");
            Console.WriteLine("  2. izveštaj_istorija");
            Console.WriteLine("  3. dijagnoza");
            Console.WriteLine("  4. nalogzainjekcije");
            Console.WriteLine("  5. stavkanaloga(za injekcije)");
            Console.WriteLine("  6. zdravstvenaustanova");
            Console.WriteLine("  7. uputzastacionarnolečenje");
            Console.WriteLine("  8. izveštajstacionarneustanove");
            Console.WriteLine("  9. uputzaambulantu_part");
            Console.WriteLine(" 10. uputzalaboratoriju");
            Console.WriteLine(" 11. sistematskipregled");
            if (!samoOperativni)
            {
                Console.WriteLine(" 12. osiguranik | 13. lekar | 14. zdravstvenikarton | 15. specijalnost | 16. odeljenje");
            }

            Console.Write("Izaberi broj ili naziv objekta: ");
            string? unos = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(unos)) return null;

            return ObjektiBaze.TryGetValue(unos, out string? stvarniNaziv) ? stvarniNaziv : unos;
        }

        private static int SledeciIntKljuč(NpgsqlConnection conn, string tabela, string kolonaPk, string? whereUslov = null, NpgsqlParameter? param = null)
        {
            string sql = $"SELECT COALESCE(MAX(\"{kolonaPk}\"), 0) + 1 FROM public.\"{tabela}\"";
            if (!string.IsNullOrWhiteSpace(whereUslov))
                sql += $" WHERE {whereUslov}";
            sql += ";";

            using var cmd = new NpgsqlCommand(sql, conn);
            if (param != null)
                cmd.Parameters.Add(param);

            object? rezultat = cmd.ExecuteScalar();
            return Convert.ToInt32(rezultat, CultureInfo.InvariantCulture);
        }

        private static object NullAkoPrazno(string? tekst) =>
            string.IsNullOrWhiteSpace(tekst) ? DBNull.Value : tekst.Trim();

        private static int? ParseIntIliNull(string? tekst) =>
            string.IsNullOrWhiteSpace(tekst) ? null : int.Parse(tekst.Trim(), CultureInfo.InvariantCulture);

        private static DateOnly? ParseDateIliNull(string? tekst) =>
            string.IsNullOrWhiteSpace(tekst) ? null : DateOnly.Parse(tekst.Trim(), CultureInfo.InvariantCulture);

        private static DateTime? ParseDateTimeIliNull(string? tekst) =>
            string.IsNullOrWhiteSpace(tekst) ? null : DateTime.Parse(tekst.Trim(), CultureInfo.InvariantCulture);

        // 1. SELECT
        private static void PrikaziObjekat()
        {
            string? objekat = IzaberiObjekat(samoOperativni: false);
            if (string.IsNullOrEmpty(objekat)) return;

            string sql = objekat == "uputzaambulantu_part"
                ? "SELECT tableoid::regclass::text AS particija, * FROM public.\"uputzaambulantu_part\" ORDER BY \"iduputa\" DESC LIMIT 20;"
                : $"SELECT * FROM public.\"{objekat}\" LIMIT 20;";

            using var conn = new NpgsqlConnection(ConnectionString);
            conn.Open();
            using var cmd = new NpgsqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();

            int brojac = 0;
            Console.WriteLine();
            while (reader.Read())
            {
                brojac++;
                var red = new List<string>();
                for (int i = 0; i < reader.FieldCount; i++)
                {
                    object val = reader.GetValue(i);
                    string tekst = val is DBNull ? "NULL" : val.ToString() ?? "";
                    red.Add($"{reader.GetName(i)}={tekst}");
                }
                Console.WriteLine(string.Join(" | ", red));
                Console.WriteLine();
            }

            if (brojac == 0)
                Console.WriteLine("Nema redova u izabranom objektu.");
        }

        // 2. INSERT
        private static void UnesiUObjekat()
        {
            string? objekat = IzaberiObjekat(samoOperativni: true);
            if (string.IsNullOrEmpty(objekat)) 
                return;

            using var conn = new NpgsqlConnection(ConnectionString);
            conn.Open();

            switch (objekat)
            {
                case "izveštaj":
                    {
                        int brojProtokola = SledeciIntKljuč(conn, "izveštaj", "brojprotokola");
                        Console.WriteLine($"Automatski dodeljen brojprotokola = {brojProtokola}");

                        Console.Write("Mesto izdavanja");
                        string? mesto = Console.ReadLine();

                        Console.Write("Id ustanove:");
                        int? idUstanove = ParseIntIliNull(Console.ReadLine());

                        Console.Write("Broj licence lekara:");
                        string? brojLicence = Console.ReadLine();

                        Console.Write("JMBG osiguranika:");
                        string? jmbg = Console.ReadLine();

                        Console.Write("Šifra dijagnoze:");
                        string? sifra = Console.ReadLine();

                        //Console.Write("Naziv dijagnoze:");
                        //string? naziv = Console.ReadLine();

                        Console.Write("Opis: ");
                        string? opis = Console.ReadLine();

                        Console.Write("Dodatni podaci (JSON, npr. {\"hitnost\":\"visoka\"} ili prazno za {}): ");
                        string? json = Console.ReadLine();
                        if (string.IsNullOrWhiteSpace(json)) json = "{}";

                        const string sql = """
                        INSERT INTO public."izveštaj"
                            ("brojprotokola", "datumivreme", "mestoizdavanja", "opis", "idustanove", "brojlicence", "jmbg", "Šifradijagnoze", dodatni_podaci)
                        VALUES
                            (@broj, NOW(), @mesto, @opis, @ustanova, @licenca, @jmbg, @sifra, CAST(@json AS jsonb));
                        """;

                        using var cmd = new NpgsqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("broj", brojProtokola);
                        cmd.Parameters.AddWithValue("mesto", NullAkoPrazno(mesto));
                        cmd.Parameters.AddWithValue("opis", NullAkoPrazno(opis));
                        //cmd.Parameters.AddWithValue("naziv", NullAkoPrazno(naziv));
                        cmd.Parameters.AddWithValue("ustanova", (object?)idUstanove ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("licenca", NullAkoPrazno(brojLicence));
                        cmd.Parameters.AddWithValue("jmbg", NullAkoPrazno(jmbg));
                        cmd.Parameters.AddWithValue("sifra", NullAkoPrazno(sifra));
                        cmd.Parameters.AddWithValue("json", json.Trim());

                        Console.WriteLine($"Uspešno uneto redova: {cmd.ExecuteNonQuery()}");
                        break;
                    }

                case "dijagnoza":
                    {
                        Console.Write("Šifra dijagnoze (npr. I10, J06): ");
                        string? sifra = Console.ReadLine();
                        Console.Write("Naziv dijagnoze: ");
                        string? naziv = Console.ReadLine();

                        const string sql = "INSERT INTO public.\"dijagnoza\" (\"šifra\", \"naziv\") VALUES (@sifra, @naziv);";
                        using var cmd = new NpgsqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("sifra", NullAkoPrazno(sifra));
                        cmd.Parameters.AddWithValue("naziv", NullAkoPrazno(naziv));

                        Console.WriteLine($"Uspešno uneto redova: {cmd.ExecuteNonQuery()}");
                        break;
                    }

                case "nalogzainjekcije":
                    {
                        int idNaloga = SledeciIntKljuč(conn, "nalogzainjekcije", "idnaloga");
                        Console.WriteLine($"Automatski dodeljen idnaloga = {idNaloga}");

                        Console.Write("Način davanja (npr. Intramuskularno, Intravenski, Supkutano): ");
                        string? nacin = Console.ReadLine();

                        Console.Write("Vremenski razmak (npr. na 12h): ");
                        string? razmak = Console.ReadLine();

                        Console.Write("Mesto davanja (U stanu osiguranika ili U zdravstvenoj ustanovi): ");
                        string? mesto = Console.ReadLine();

                        Console.Write("Datum naloga (YYYY-MM-DD, prazno za danasnji): ");
                        string? datumStr = Console.ReadLine();
                        DateOnly datum = string.IsNullOrWhiteSpace(datumStr)
                            ? DateOnly.FromDateTime(DateTime.Today)
                            : DateOnly.Parse(datumStr.Trim(), CultureInfo.InvariantCulture);

                        Console.Write("Id ustanove (int): ");
                        int? idUstanove = ParseIntIliNull(Console.ReadLine());

                        Console.Write("JMBG osiguranika: ");
                        string? jmbg = Console.ReadLine();

                        Console.Write("Broj licence lekara: ");
                        string? licenca = Console.ReadLine();

                        const string sql = """
                        INSERT INTO public."nalogzainjekcije"
                            ("idnaloga", "načindavanja", "vremenskirazmak", "mestodavanja", "datumnaloga", "idustanove", "jmbg", "brojlicence")
                        VALUES
                            (@id, @nacin, @razmak, @mesto, @datum, @ustanova, @jmbg, @licenca);
                        """;

                        using var cmd = new NpgsqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("id", idNaloga);
                        cmd.Parameters.AddWithValue("nacin", NullAkoPrazno(nacin));
                        cmd.Parameters.AddWithValue("razmak", NullAkoPrazno(razmak));
                        cmd.Parameters.AddWithValue("mesto", NullAkoPrazno(mesto));
                        cmd.Parameters.AddWithValue("datum", datum);
                        cmd.Parameters.AddWithValue("ustanova", (object?)idUstanove ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("jmbg", NullAkoPrazno(jmbg));
                        cmd.Parameters.AddWithValue("licenca", NullAkoPrazno(licenca));

                        Console.WriteLine($"Uspešno uneto redova: {cmd.ExecuteNonQuery()}");
                        break;
                    }

                case "stavkanaloga":
                    {
                        Console.Write("Id naloga (FK na nalogzainjekcije): ");
                        int idNaloga = int.Parse(Console.ReadLine() ?? "0", CultureInfo.InvariantCulture);

                        int redniBroj = SledeciIntKljuč(
                            conn,
                            "stavkanaloga",
                            "rednibroj",
                            "\"idnaloga\" = @idn",
                            new NpgsqlParameter("idn", idNaloga)
                        );
                        Console.WriteLine($"Automatski dodeljen rednibroj = {redniBroj} (mestodavanja i datumnaloga popunjava triger)");

                        Console.Write("Dato ampula tekstom broj i jedinica mere (npr. 5ml): ");
                        string? dato = Console.ReadLine();

                        Console.Write("Propisano ampula tekstom broj i jedinica mere (npr. 5ml): ");
                        string? propisano = Console.ReadLine();

                        Console.Write("Naziv i jačina leka: ");
                        string? nazivJacina = Console.ReadLine();

                        const string sql = """
                        INSERT INTO public."stavkanaloga"
                            ("idnaloga", "rednibroj", "dato", "propisano", "nazivjačina")
                        VALUES
                            (@id, @rb, @dato, @propisano, @naziv);
                        """;

                        using var cmd = new NpgsqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("id", idNaloga);
                        cmd.Parameters.AddWithValue("rb", redniBroj);
                        cmd.Parameters.AddWithValue("dato", NullAkoPrazno(dato));
                        cmd.Parameters.AddWithValue("propisano", NullAkoPrazno(propisano));
                        cmd.Parameters.AddWithValue("naziv", NullAkoPrazno(nazivJacina));

                        Console.WriteLine($"Uspešno uneto redova: {cmd.ExecuteNonQuery()}");
                        break;
                    }

                case "zdravstvenaustanova":
                    {
                        int idUstanove = SledeciIntKljuč(conn, "zdravstvenaustanova", "idustanove");
                        Console.WriteLine($"Automatski dodeljen idustanove = {idUstanove}");

                        Console.Write("Naziv ustanove: ");
                        string? naziv = Console.ReadLine();
                        Console.Write("Adresa: ");
                        string? adresa = Console.ReadLine();
                        Console.Write("Email: ");
                        string? email = Console.ReadLine();
                        Console.Write("Telefon: ");
                        string? telefon = Console.ReadLine();

                        const string sql = """
                        INSERT INTO public."zdravstvenaustanova"
                            ("idustanove", "naziv", "adresa", "email", "telefon")
                        VALUES
                            (@id, @naziv, @adresa, @email, @telefon);
                        """;

                        using var cmd = new NpgsqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("id", idUstanove);
                        cmd.Parameters.AddWithValue("naziv", NullAkoPrazno(naziv));
                        cmd.Parameters.AddWithValue("adresa", NullAkoPrazno(adresa));
                        cmd.Parameters.AddWithValue("email", NullAkoPrazno(email));
                        cmd.Parameters.AddWithValue("telefon", NullAkoPrazno(telefon));

                        Console.WriteLine($"Uspešno uneto redova: {cmd.ExecuteNonQuery()}");
                        break;
                    }

                case "uputzastacionarnolečenje":
                    {
                        int idUputa = SledeciIntKljuč(conn, "uputzastacionarnolečenje", "iduputa");
                        Console.WriteLine($"Automatski dodeljen iduputa = {idUputa}");

                        Console.Write("Broj kartona protokola: ");
                        string? brKartona = Console.ReadLine();

                        Console.Write("Datum izdavanja (YYYY-MM-DD, prazno za danas): ");
                        string? datumStr = Console.ReadLine();
                        DateOnly datum = string.IsNullOrWhiteSpace(datumStr)
                            ? DateOnly.FromDateTime(DateTime.Today)
                            : DateOnly.Parse(datumStr.Trim(), CultureInfo.InvariantCulture);

                        Console.Write("Id odeljenja (int): ");
                        int? idOdeljenja = ParseIntIliNull(Console.ReadLine());

                        Console.Write("Broj licence lekara: ");
                        string? licenca = Console.ReadLine();

                        Console.Write("JMBG osiguranika: ");
                        string? jmbg = Console.ReadLine();

                        Console.Write("Dijagnoza (šifra): ");
                        string? dijagnoza = Console.ReadLine();

                        Console.Write("Iz ustanove (int id): ");
                        int? izUstanove = ParseIntIliNull(Console.ReadLine());

                        Console.Write("Za ustanovu (int id): ");
                        int? zaUstanovu = ParseIntIliNull(Console.ReadLine());

                        const string sql = """
                        INSERT INTO public."uputzastacionarnolečenje"
                            ("iduputa", "brojkartonaprotokola", "datumizdavanja", "idodeljenja", "brojlicence", "jmbg", "dijagnoza", "izustanove", "zaustanovu")
                        VALUES
                            (@id, @karton, @datum, @odeljenje, @licenca, @jmbg, @dijagnoza, @iz, @za);
                        """;

                        using var cmd = new NpgsqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("id", idUputa);
                        cmd.Parameters.AddWithValue("karton", NullAkoPrazno(brKartona));
                        cmd.Parameters.AddWithValue("datum", datum);
                        cmd.Parameters.AddWithValue("odeljenje", (object?)idOdeljenja ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("licenca", NullAkoPrazno(licenca));
                        cmd.Parameters.AddWithValue("jmbg", NullAkoPrazno(jmbg));
                        cmd.Parameters.AddWithValue("dijagnoza", NullAkoPrazno(dijagnoza));
                        cmd.Parameters.AddWithValue("iz", (object?)izUstanove ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("za", (object?)zaUstanovu ?? DBNull.Value);

                        Console.WriteLine($"Uspešno uneto redova: {cmd.ExecuteNonQuery()}");
                        break;
                    }

                case "izveštajstacionarneustanove":
                    {
                        int brojEvidencije = SledeciIntKljuč(conn, "izveštajstacionarneustanove", "brojevidencije");
                        Console.WriteLine($"Automatski dodeljen brojevidencije = {brojEvidencije} (nazivustanove popunjava triger)");

                        Console.Write("Datum izveštaja (YYYY-MM-DD, prazno za danas): ");
                        string? datumStr = Console.ReadLine();
                        DateOnly datum = string.IsNullOrWhiteSpace(datumStr)
                            ? DateOnly.FromDateTime(DateTime.Today)
                            : DateOnly.Parse(datumStr.Trim(), CultureInfo.InvariantCulture);

                        Console.Write("Razlog nezadržavanja (opciono): ");
                        string? razlog = Console.ReadLine();

                        Console.Write("Nalaz i mišljenje: ");
                        string? nalaz = Console.ReadLine();

                        Console.Write("Boluje od: ");
                        string? bolujeOd = Console.ReadLine();

                        Console.Write("Id uputa (FK na uputzastacionarnolečenje): ");
                        int? idUputa = ParseIntIliNull(Console.ReadLine());

                        const string sql = """
                        INSERT INTO public."izveštajstacionarneustanove"
                            ("brojevidencije", "datumizveštaja", "razlognezadržavanja", "nalazimišljenje", "bolujeod", "iduputa")
                        VALUES
                            (@id, @datum, @razlog, @nalaz, @boluje, @uput);
                        """;

                        using var cmd = new NpgsqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("id", brojEvidencije);
                        cmd.Parameters.AddWithValue("datum", datum);
                        cmd.Parameters.AddWithValue("razlog", NullAkoPrazno(razlog));
                        cmd.Parameters.AddWithValue("nalaz", NullAkoPrazno(nalaz));
                        cmd.Parameters.AddWithValue("boluje", NullAkoPrazno(bolujeOd));
                        cmd.Parameters.AddWithValue("uput", (object?)idUputa ?? DBNull.Value);

                        Console.WriteLine($"Uspešno uneto redova: {cmd.ExecuteNonQuery()}");
                        break;
                    }

                case "uputzaambulantu_part":
                    {
                        int idUputa = SledeciIntKljuč(conn, "uputzaambulantu_part", "iduputa");
                        Console.WriteLine($"Automatski dodeljen iduputa = {idUputa}");

                        Console.Write("Datum izdavanja (YYYY-MM-DD, npr. 2025-05-10, 2026-03-18 ili 2024-01-15): ");
                        DateOnly datum = DateOnly.Parse(Console.ReadLine() ?? "", CultureInfo.InvariantCulture);

                        Console.Write("Razlog upućivanja: ");
                        string? razlog = Console.ReadLine();

                        Console.Write("JMBG osiguranika: ");
                        string? jmbg = Console.ReadLine();

                        Console.Write("Iz ustanove (int): ");
                        int izUstanove = int.Parse(Console.ReadLine() ?? "0", CultureInfo.InvariantCulture);

                        Console.Write("Za ustanovu (int): ");
                        int zaUstanovu = int.Parse(Console.ReadLine() ?? "0", CultureInfo.InvariantCulture);

                        Console.Write("Id specijalnosti (int): ");
                        int idSpecijalnost = int.Parse(Console.ReadLine() ?? "0", CultureInfo.InvariantCulture);

                        Console.Write("Broj licence lekara: ");
                        string? licenca = Console.ReadLine();

                        const string sql = """
                        INSERT INTO public."uputzaambulantu_part"
                            ("iduputa", "datumizdavanja", "razlogupućivanja", "jmbg", "izustanove", "zaustanovu", "idspecijalnost", "brojlicence")
                        VALUES
                            (@id, @datum, @razlog, @jmbg, @iz, @za, @spec, @licenca);
                        """;

                        using var cmd = new NpgsqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("id", idUputa);
                        cmd.Parameters.AddWithValue("datum", datum);
                        cmd.Parameters.AddWithValue("razlog", NullAkoPrazno(razlog));
                        cmd.Parameters.AddWithValue("jmbg", NullAkoPrazno(jmbg));
                        cmd.Parameters.AddWithValue("iz", izUstanove);
                        cmd.Parameters.AddWithValue("za", zaUstanovu);
                        cmd.Parameters.AddWithValue("spec", idSpecijalnost);
                        cmd.Parameters.AddWithValue("licenca", NullAkoPrazno(licenca));

                        Console.WriteLine($"Uspešno uneto redova (rutirano u odgovarajuću particiju): {cmd.ExecuteNonQuery()}");
                        break;
                    }

                case "uputzalaboratoriju":
                    {
                        int idUputa = SledeciIntKljuč(conn, "uputzalaboratoriju", "iduputa");
                        Console.WriteLine($"Automatski dodeljen iduputa = {idUputa} (INSTEAD OF INSERT triger upisuje u obe vertikalne particije)");

                        Console.Write("Datum izdavanja (YYYY-MM-DD, prazno za danas): ");
                        string? datumStr = Console.ReadLine();
                        DateOnly datumIzdavanja = string.IsNullOrWhiteSpace(datumStr)
                            ? DateOnly.FromDateTime(DateTime.Today)
                            : DateOnly.Parse(datumStr.Trim(), CultureInfo.InvariantCulture);

                        Console.Write("Datum i vreme uzimanja materijala (YYYY-MM-DD HH:mm, prazno za sada): ");
                        string? dtUzorakStr = Console.ReadLine();
                        DateTime datumUzimanja = string.IsNullOrWhiteSpace(dtUzorakStr)
                            ? DateTime.Now
                            : DateTime.Parse(dtUzorakStr.Trim(), CultureInfo.InvariantCulture);

                        Console.Write("Broj licence lekara: ");
                        string? licenca = Console.ReadLine();

                        Console.Write("Šifra dijagnoze: ");
                        string? sifra = Console.ReadLine();

                        Console.Write("Iz ustanove (int): ");
                        int? izUstanove = ParseIntIliNull(Console.ReadLine());

                        Console.Write("Za ustanovu (int): ");
                        int? zaUstanovu = ParseIntIliNull(Console.ReadLine());

                        Console.Write("JMBG osiguranika: ");
                        string? jmbg = Console.ReadLine();

                        const string sql = """
                        INSERT INTO public."uputzalaboratoriju"
                            ("iduputa", "datumizdavanja", "datumivremeuzimanjamaterijala", "brojlicence", "Šifradijagnoze", "izustanove", "zaustanovu", "jmbg")
                        VALUES
                            (@id, @datIzd, @datUz, @licenca, @sifra, @iz, @za, @jmbg);
                        """;

                        using var cmd = new NpgsqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("id", idUputa);
                        cmd.Parameters.AddWithValue("datIzd", datumIzdavanja);
                        cmd.Parameters.AddWithValue("datUz", datumUzimanja);
                        cmd.Parameters.AddWithValue("licenca", NullAkoPrazno(licenca));
                        cmd.Parameters.AddWithValue("sifra", NullAkoPrazno(sifra));
                        cmd.Parameters.AddWithValue("iz", (object?)izUstanove ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("za", (object?)zaUstanovu ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("jmbg", NullAkoPrazno(jmbg));

                        Console.WriteLine($"Uspešno uneto kroz view uputzalaboratoriju: {cmd.ExecuteNonQuery()}");
                        break;
                    }

                case "sistematskipregled":
                    {
                        Console.Write("Broj kartona (FK na zdravstvenikarton): ");
                        int? brojKartona = ParseIntIliNull(Console.ReadLine());

                        int redniBroj = SledeciIntKljuč(
                            conn,
                            "sistematskipregled",
                            "rednibroj",
                            "\"brojkartona\" = @bk",
                            new NpgsqlParameter("bk", brojKartona)
                        );
                        Console.WriteLine($"Automatski dodeljen rednibroj = {redniBroj}");

                        Console.Write("Datum pregleda (YYYY-MM-DD, prazno za danas): ");
                        string? datumStr = Console.ReadLine();
                        DateOnly datum = string.IsNullOrWhiteSpace(datumStr)
                            ? DateOnly.FromDateTime(DateTime.Today)
                            : DateOnly.Parse(datumStr.Trim(), CultureInfo.InvariantCulture);

                        Console.Write("Opis pregleda: ");
                        string? opis = Console.ReadLine();

                        Console.Write("Preduzete mere: ");
                        string? mere = Console.ReadLine();

                        const string sql = """
                        INSERT INTO public."sistematskipregled"
                            ("brojkartona", "rednibroj", "datumpregleda", "opispregleda", "preduzetemere")
                        VALUES
                            (@bk, @rb, @datum, @opis, @mere);
                        """;

                        using var cmd = new NpgsqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("bk", (object?) brojKartona ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("rb", redniBroj);
                        cmd.Parameters.AddWithValue("datum", datum);
                        cmd.Parameters.AddWithValue("opis", NullAkoPrazno(opis));
                        cmd.Parameters.AddWithValue("mere", NullAkoPrazno(mere));

                        Console.WriteLine($"Uspešno uneto redova: {cmd.ExecuteNonQuery()}");
                        break;
                    }

                default:
                    Console.WriteLine("Za izabrani objekat nije definisan poseban INSERT obrazac.");
                    break;
            }
        }

        // 3. UPDATE
        private static void IzmeniUObjektu()
        {
            string? objekat = IzaberiObjekat(samoOperativni: true);
            if (string.IsNullOrEmpty(objekat)) return;

            using var conn = new NpgsqlConnection(ConnectionString);
            conn.Open();

            switch (objekat)
            {
                case "izveštaj":
                    {
                        Console.Write("Broj protokola reda koji menjaš: ");
                        int brojProtokola = int.Parse(Console.ReadLine() ?? "0", CultureInfo.InvariantCulture);

                        Console.Write("Nova šifra dijagnoze (ostavi prazno da zadržiš postojeću): ");
                        string? novaSifra = Console.ReadLine();

                        Console.Write("Novi naziv dijagnoze (ostavi prazno da zadržiš postojeći; nije dozvoljena direktna aizmena): ");
                        string? noviNaziv = Console.ReadLine();

                        Console.Write("Novi opis (ostavi prazno da zadržiš postojeći): ");
                        string? noviOpis = Console.ReadLine();

                        Console.Write("Novi JSON dodatni_podaci (ostavi prazno da zadržiš postojeći): ");
                        string? noviJson = Console.ReadLine();

                        const string sql = """
                        UPDATE public."izveštaj"
                        SET "Šifradijagnoze" = COALESCE(@sifra, "Šifradijagnoze"),
                            "nazivdijagnoze" = COALESCE(@naziv, "nazivdijagnoze"),
                            "opis" = COALESCE(@opis, "opis"),
                            dodatni_podaci = COALESCE(CAST(@json AS jsonb), dodatni_podaci)
                        WHERE "brojprotokola" = @broj;
                        """;

                        using var cmd = new NpgsqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("sifra", NullAkoPrazno(novaSifra));
                        cmd.Parameters.AddWithValue("naziv", NullAkoPrazno(noviNaziv));
                        cmd.Parameters.AddWithValue("opis", NullAkoPrazno(noviOpis));
                        cmd.Parameters.AddWithValue("json", NullAkoPrazno(noviJson));
                        cmd.Parameters.AddWithValue("broj", brojProtokola);

                        Console.WriteLine($"Uspešno izmenjeno redova: {cmd.ExecuteNonQuery()}");
                        break;
                    }

                case "dijagnoza":
                    {
                        Console.Write("Šifra dijagnoze za izmenu: ");
                        string sifra = (Console.ReadLine() ?? "").Trim();
                        Console.Write("Novi naziv dijagnoze: ");
                        string naziv = (Console.ReadLine() ?? "").Trim();

                        const string sql = "UPDATE public.\"dijagnoza\" SET \"naziv\" = @naziv WHERE \"Šifra\" = @sifra;";
                        using var cmd = new NpgsqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("naziv", naziv);
                        cmd.Parameters.AddWithValue("sifra", sifra);

                        Console.WriteLine($"Uspešno izmenjeno redova: {cmd.ExecuteNonQuery()}");
                        break;
                    }

                case "nalogzainjekcije":
                    {
                        Console.Write("Id naloga za izmenu: ");
                        int idNaloga = int.Parse(Console.ReadLine() ?? "0", CultureInfo.InvariantCulture);

                        Console.Write("Novi način davanja (prazno za bez izmene): ");
                        string? nacin = Console.ReadLine();

                        Console.Write("Novo mesto davanja (prazno za bez izmene): ");
                        string? mesto = Console.ReadLine();

                        Console.Write("Novi datum naloga YYYY-MM-DD (prazno za bez izmene): ");
                        DateOnly? datum = ParseDateIliNull(Console.ReadLine());

                        const string sql = """
                        UPDATE public."nalogzainjekcije"
                        SET "načindavanja" = COALESCE(@nacin, "načindavanja"),
                            "mestodavanja" = COALESCE(@mesto, "mestodavanja"),
                            "datumnaloga" = COALESCE(@datum, "datumnaloga")
                        WHERE "idnaloga" = @id;
                        """;

                        using var cmd = new NpgsqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("nacin", NullAkoPrazno(nacin));
                        cmd.Parameters.AddWithValue("mesto", NullAkoPrazno(mesto));
                        cmd.Parameters.AddWithValue("datum", (object?)datum ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("id", idNaloga);

                        Console.WriteLine($"Uspešno izmenjeno redova: {cmd.ExecuteNonQuery()}");
                        break;
                    }

                case "stavkanaloga":
                    {
                        Console.Write("Id naloga stavke: ");
                        int idNaloga = int.Parse(Console.ReadLine() ?? "0", CultureInfo.InvariantCulture);

                        Console.Write("Redni broj stavke: ");
                        int redniBroj = int.Parse(Console.ReadLine() ?? "0", CultureInfo.InvariantCulture);

                        Console.Write("Novo dato ampula (prazno za bez izmene): ");
                        string? dato = Console.ReadLine();

                        Console.Write("Novo propisano ampula (prazno za bez izmene): ");
                        string? propisano = Console.ReadLine();

                        Console.Write("Novo mesto davanja (prazno za bez izmene; nije dozvoljena direktna izmena): ");
                        string? mesto = Console.ReadLine();

                        Console.Write("Novi datum naloga YYYY-MM-DD (prazno za bez izmene; nije dozvoljena direktna izmena): ");
                        DateOnly? datum = ParseDateIliNull(Console.ReadLine());

                        const string sql = """
                        UPDATE public."stavkanaloga"
                        SET "dato" = COALESCE(@dato, "dato"),
                            "propisano" = COALESCE(@propisano, "propisano"),
                            "mestodavanja" = COALESCE(@mesto, "mestodavanja"),
                            "datumnaloga" = COALESCE(@datum, "datumnaloga")
                        WHERE "idnaloga" = @id AND "rednibroj" = @rb;
                        """;

                        using var cmd = new NpgsqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("dato", NullAkoPrazno(dato));
                        cmd.Parameters.AddWithValue("propisano", NullAkoPrazno(propisano));
                        cmd.Parameters.AddWithValue("mesto", NullAkoPrazno(mesto));
                        cmd.Parameters.AddWithValue("datum", (object?)datum ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("id", idNaloga);
                        cmd.Parameters.AddWithValue("rb", redniBroj);

                        Console.WriteLine($"Uspešno izmenjeno redova: {cmd.ExecuteNonQuery()}");
                        break;
                    }

                case "zdravstvenaustanova":
                    {
                        Console.Write("Id ustanove za izmenu: ");
                        int idUstanove = int.Parse(Console.ReadLine() ?? "0", CultureInfo.InvariantCulture);

                        Console.Write("Novi naziv ustanove: ");
                        string naziv = (Console.ReadLine() ?? "").Trim();

                        const string sql = "UPDATE public.\"zdravstvenaustanova\" SET \"naziv\" = @naziv WHERE \"idustanove\" = @id;";
                        using var cmd = new NpgsqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("naziv", naziv);
                        cmd.Parameters.AddWithValue("id", idUstanove);

                        Console.WriteLine($"Uspešno izmenjeno redova: {cmd.ExecuteNonQuery()}");
                        break;
                    }

                case "uputzastacionarnolečenje":
                    {
                        Console.Write("Id uputa za stacionarno lečenje: ");
                        int idUputa = int.Parse(Console.ReadLine() ?? "0", CultureInfo.InvariantCulture);

                        Console.Write("Novi ID ustanove u koju se upućuje: ");
                        int zaUstanovu = int.Parse(Console.ReadLine() ?? "0", CultureInfo.InvariantCulture);

                        const string sql = "UPDATE public.\"uputzastacionarnolečenje\" SET \"zaustanovu\" = @za WHERE \"iduputa\" = @id;";
                        using var cmd = new NpgsqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("za", zaUstanovu);
                        cmd.Parameters.AddWithValue("id", idUputa);

                        Console.WriteLine($"Uspešno izmenjeno redova: {cmd.ExecuteNonQuery()}");
                        break;
                    }

                case "izveštajstacionarneustanove":
                    {
                        Console.Write("Broj evidencije izveštaja stacionarne ustanove: ");
                        int brojEvidencije = int.Parse(Console.ReadLine() ?? "0", CultureInfo.InvariantCulture);

                        Console.Write("Novi nalaz i mišljenje (prazno za bez izmene): ");
                        string? nalaz = Console.ReadLine();

                        Console.Write("Novi ID uputa (prazno za bez izmene; triger ako se promeni): ");
                        int? noviUput = ParseIntIliNull(Console.ReadLine());

                        Console.Write("Novi naziv ustanove (prazno za bez izmene; nije dozvoljena direktna izmena): ");
                        string? nazivUstanove = Console.ReadLine();

                        const string sql = """
                        UPDATE public."izveštajstacionarneustanove"
                        SET "nalazimišljenje" = COALESCE(@nalaz, "nalazimišljenje"),
                            "iduputa" = COALESCE(@uput, "iduputa"),
                            "nazivustanove" = COALESCE(@naziv, "nazivustanove")
                        WHERE "brojevidencije" = @id;
                        """;

                        using var cmd = new NpgsqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("nalaz", NullAkoPrazno(nalaz));
                        cmd.Parameters.AddWithValue("uput", (object?)noviUput ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("naziv", NullAkoPrazno(nazivUstanove));
                        cmd.Parameters.AddWithValue("id", brojEvidencije);

                        Console.WriteLine($"Uspešno izmenjeno redova: {cmd.ExecuteNonQuery()}");
                        break;
                    }

                case "uputzaambulantu_part":
                    {
                        Console.Write("Id uputa: ");
                        int idUputa = int.Parse(Console.ReadLine() ?? "0", CultureInfo.InvariantCulture);

                       
                        Console.Write("Novi razlog upućivanja: ");
                        string razlog = (Console.ReadLine() ?? "").Trim();

                        const string sql = """
                        UPDATE public."uputzaambulantu_part"
                        SET "razlogupućivanja" = @razlog
                        WHERE "iduputa" = @id;
                        """;

                        using var cmd = new NpgsqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("razlog", razlog);
                        cmd.Parameters.AddWithValue("id", idUputa);

                        Console.WriteLine($"Uspešno izmenjeno redova: {cmd.ExecuteNonQuery()}");
                        break;
                    }

                case "uputzalaboratoriju":
                    {
                        Console.Write("Id uputa za laboratoriju (INSTEAD OF UPDATE triger ažurira obe vertikalne particije): ");
                        int idUputa = int.Parse(Console.ReadLine() ?? "0", CultureInfo.InvariantCulture);

                        Console.Write("Nova šifra dijagnoze (prazno za bez izmene): ");
                        string? sifra = Console.ReadLine();

                        Console.Write("Novi datum izdavanja YYYY-MM-DD (prazno za bez izmene):");
                        DateOnly? datIzd = ParseDateIliNull(Console.ReadLine());

                        Console.Write("Novi datum i vreme uzimanja materijala YYYY-MM-DD HH:mm (prazno za bez izmene): ");
                        DateTime? datUz = ParseDateTimeIliNull(Console.ReadLine());

                        const string sql = """
                        UPDATE public."uputzalaboratoriju"
                        SET "Šifradijagnoze" = COALESCE(@sifra, "Šifradijagnoze"),
                            "datumivremeuzimanjamaterijala" = COALESCE(@datUz, "datumivremeuzimanjamaterijala"),
                            "datumizdavanja" = COALESCE(@datIzd, "datumizdavanja")
                        WHERE "iduputa" = @id;
                        """;

                        using var cmd = new NpgsqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("sifra", NullAkoPrazno(sifra));
                        cmd.Parameters.AddWithValue("datUz", (object?)datUz ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("datIzd", (object?)datIzd ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("id", idUputa);

                        Console.WriteLine($"Uspešno izmenjeno kroz pogled uputzalaboratoriju: {cmd.ExecuteNonQuery()}");
                        break;
                    }

                case "sistematskipregled":
                    {
                        Console.Write("Broj kartona: ");
                        int brojKartona = int.Parse(Console.ReadLine() ?? "0", CultureInfo.InvariantCulture);

                        Console.Write("Redni broj pregleda: ");
                        int redniBroj = int.Parse(Console.ReadLine() ?? "0", CultureInfo.InvariantCulture);

                        Console.Write("Novi opis pregleda (prazno za bez izmene): ");
                        string? opis = Console.ReadLine();

                        Console.Write("Nova vrednost JeAktuelan (true/false ili prazno; nije dozvoljena direktna izmena): ");
                        string? aktuelanStr = Console.ReadLine()?.Trim();
                        bool? jeAktuelan = string.IsNullOrEmpty(aktuelanStr) ? null : bool.Parse(aktuelanStr);

                        const string sql = """
                        UPDATE public."sistematskipregled"
                        SET "opispregleda" = COALESCE(@opis, "opispregleda"),
                            "JeAktuelan" = COALESCE(@aktuelan, "JeAktuelan")
                        WHERE "brojkartona" = @bk AND "rednibroj" = @rb;
                        """;

                        using var cmd = new NpgsqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("opis", NullAkoPrazno(opis));
                        cmd.Parameters.AddWithValue("aktuelan", (object?)jeAktuelan ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("bk", brojKartona);
                        cmd.Parameters.AddWithValue("rb", redniBroj);

                        Console.WriteLine($"Uspešno izmenjeno redova: {cmd.ExecuteNonQuery()}");
                        break;
                    }

                default:
                    Console.WriteLine("Za izabrani objekat nije definisan poseban UPDATE obrazac.");
                    break;
            }
        }

        // 4. DELETE
        private static void ObrisiIzObjekta()
        {
            string? objekat = IzaberiObjekat(samoOperativni: true);
            if (string.IsNullOrEmpty(objekat)) return;

            using var conn = new NpgsqlConnection(ConnectionString);
            conn.Open();

            switch (objekat)
            {
                case "izveštaj":
                    {
                        Console.Write("Broj protokola za brisanje (AFTER DELETE triger upisuje DELETE zapis u izveštaj_istorija): ");
                        int broj = int.Parse(Console.ReadLine() ?? "0", CultureInfo.InvariantCulture);
                        using var cmd = new NpgsqlCommand("DELETE FROM public.\"izveštaj\" WHERE \"brojprotokola\" = @id;", conn);
                        cmd.Parameters.AddWithValue("id", broj);
                        Console.WriteLine($"Uspešno obrisano redova: {cmd.ExecuteNonQuery()}");
                        break;
                    }

                case "dijagnoza":
                    {
                        Console.Write("Šifra dijagnoze za brisanje (FK zabranjuje ako postoji izveštaj): ");
                        string sifra = (Console.ReadLine() ?? "").Trim();
                        using var cmd = new NpgsqlCommand("DELETE FROM public.\"dijagnoza\" WHERE \"šifra\" = @id;", conn);
                        cmd.Parameters.AddWithValue("id", sifra);
                        Console.WriteLine($"Uspešno obrisano redova: {cmd.ExecuteNonQuery()}");
                        break;
                    }

                case "nalogzainjekcije":
                    {
                        Console.Write("Id naloga za brisanje: ");
                        int id = int.Parse(Console.ReadLine() ?? "0", CultureInfo.InvariantCulture);
                        using var cmd = new NpgsqlCommand("DELETE FROM public.\"nalogzainjekcije\" WHERE \"idnaloga\" = @id;", conn);
                        cmd.Parameters.AddWithValue("id", id);
                        Console.WriteLine($"Uspešno obrisano redova: {cmd.ExecuteNonQuery()}");
                        break;
                    }

                case "stavkanaloga":
                    {
                        Console.Write("Id naloga: ");
                        int id = int.Parse(Console.ReadLine() ?? "0", CultureInfo.InvariantCulture);
                        Console.Write("Redni broj stavke: ");
                        int rb = int.Parse(Console.ReadLine() ?? "0", CultureInfo.InvariantCulture);
                        using var cmd = new NpgsqlCommand("DELETE FROM public.\"stavkanaloga\" WHERE \"idnaloga\" = @id AND \"rednibroj\" = @rb;", conn);
                        cmd.Parameters.AddWithValue("id", id);
                        cmd.Parameters.AddWithValue("rb", rb);
                        Console.WriteLine($"Uspešno obrisano redova: {cmd.ExecuteNonQuery()}");
                        break;
                    }

                case "zdravstvenaustanova":
                    {
                        Console.Write("Id ustanove za brisanje: ");
                        int id = int.Parse(Console.ReadLine() ?? "0", CultureInfo.InvariantCulture);
                        using var cmd = new NpgsqlCommand("DELETE FROM public.\"zdravstvenaustanova\" WHERE \"idustanove\" = @id;", conn);
                        cmd.Parameters.AddWithValue("id", id);
                        Console.WriteLine($"Uspešno obrisano redova: {cmd.ExecuteNonQuery()}");
                        break;
                    }

                case "uputzastacionarnolečenje":
                    {
                        Console.Write("Id uputa za stacionarno lečenje: ");
                        int id = int.Parse(Console.ReadLine() ?? "0", CultureInfo.InvariantCulture);
                        using var cmd = new NpgsqlCommand("DELETE FROM public.\"uputzastacionarnolečenje\" WHERE \"iduputa\" = @id;", conn);
                        cmd.Parameters.AddWithValue("id", id);
                        Console.WriteLine($"Uspešno obrisano redova: {cmd.ExecuteNonQuery()}");
                        break;
                    }

                case "izveštajstacionarneustanove":
                    {
                        Console.Write("Broj evidencije izveštaja stacionarne ustanove: ");
                        int id = int.Parse(Console.ReadLine() ?? "0", CultureInfo.InvariantCulture);
                        using var cmd = new NpgsqlCommand("DELETE FROM public.\"izveštajstacionarneustanove\" WHERE \"brojevidencije\" = @id;", conn);
                        cmd.Parameters.AddWithValue("id", id);
                        Console.WriteLine($"Uspešno obrisano redova: {cmd.ExecuteNonQuery()}");
                        break;
                    }

                case "uputzaambulantu_part":
                    {
                        Console.Write("Id uputa: ");
                        int id = int.Parse(Console.ReadLine() ?? "0", CultureInfo.InvariantCulture);
                        Console.Write("Datum izdavanja (YYYY-MM-DD): ");
                        DateOnly datum = DateOnly.Parse(Console.ReadLine() ?? "", CultureInfo.InvariantCulture);
                        using var cmd = new NpgsqlCommand("DELETE FROM public.\"uputzaambulantu_part\" WHERE \"iduputa\" = @id AND \"datumizdavanja\" = @datum;", conn);
                        cmd.Parameters.AddWithValue("id", id);
                        cmd.Parameters.AddWithValue("datum", datum);
                        Console.WriteLine($"Uspešno obrisano redova: {cmd.ExecuteNonQuery()}");
                        break;
                    }

                case "uputzalaboratoriju":
                    {
                        Console.Write("Id uputa za laboratoriju (INSTEAD OF DELETE triger briše iz obe vertikalne particije): ");
                        int id = int.Parse(Console.ReadLine() ?? "0", CultureInfo.InvariantCulture);
                        using var cmd = new NpgsqlCommand("DELETE FROM public.\"uputzalaboratoriju\" WHERE \"iduputa\" = @id;", conn);
                        cmd.Parameters.AddWithValue("id", id);
                        Console.WriteLine($"Uspešno obrisano kroz pogled uputzalaboratoriju: {cmd.ExecuteNonQuery()}");
                        break;
                    }

                case "sistematskipregled":
                    {
                        Console.Write("Broj kartona: ");
                        int bk = int.Parse(Console.ReadLine() ?? "0", CultureInfo.InvariantCulture); Console.Write("Redni broj pregleda (ako brišeš aktuelni, triger prebacuje JeAktuelan na sledeći najnoviji): ");
                        int rb = int.Parse(Console.ReadLine() ?? "0", CultureInfo.InvariantCulture);
                        using var cmd = new NpgsqlCommand("DELETE FROM public.\"sistematskipregled\" WHERE \"brojkartona\" = @bk AND \"rednibroj\" = @rb;", conn);
                        cmd.Parameters.AddWithValue("bk", bk);
                        cmd.Parameters.AddWithValue("rb", rb);
                        Console.WriteLine($"Uspešno obrisano redova: {cmd.ExecuteNonQuery()}");
                        break;
                    }

                default:
                    Console.WriteLine("Za izabrani objekat nije definisan poseban DELETE obrazac.");
                    break;
            }
        }

        // 5. PROCEDURA 
        private static void PozoviProceduruNacinaDavanja()
        {
            Console.Write("Unesi dozvoljene načine davanja odvojene zarezom (npr. Intramuskularno,Intravenski,Supkutano): ");
            string[] vrednosti = (Console.ReadLine() ?? "")
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            const string sql = "CALL public.azuriraj_nacine_davanja_proc(@vrednosti);";

            using var conn = new NpgsqlConnection(ConnectionString);
            conn.Open();
            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("vrednosti", vrednosti);

            cmd.ExecuteNonQuery();
            Console.WriteLine("Procedura je uspešno izvršena i CHECK ograničenje chk_nalog_nacin_davanja je ažurirano.");
        }

        // 6. 4a - hibridni
        private static void HibridniUpit4a()
        {
            Console.Write("Unesi vrednost za hitnost (npr. visoka, srednja, niska): ");
            string hitnost = Console.ReadLine()?.Trim() ?? "visoka";
            string filterJson = $"{{\"hitnost\":\"{hitnost}\"}}";

            const string sql = """
                SELECT
                    i."brojprotokola",
                    o."ime",
                    o."prezime",
                    i."nazivdijagnoze",
                    i.dodatni_podaci ->> 'hitnost' AS hitnost,
                    i.dodatni_podaci::text AS dodatni_podaci_tekst
                FROM public."izveštaj" i
                JOIN public."osiguranik" o
                    ON (o."jmbg")::text = (i."jmbg")::text
                WHERE i.dodatni_podaci @> CAST(@filter AS jsonb)
                ORDER BY i."datumivreme" DESC
                LIMIT 20;
                """;

            using var conn = new NpgsqlConnection(ConnectionString);
            conn.Open();
            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("filter", filterJson);
            using var reader = cmd.ExecuteReader();

            int brojac = 0;
            while (reader.Read())
            {
                brojac++;
                Console.WriteLine(
                    $"Protokol={reader["brojprotokola"]} | " +
                    $"Pacijent={reader["ime"]} {reader["prezime"]} | " +
                    $"Dijagnoza={reader["nazivdijagnoze"]} | " +
                    $"Hitnost={reader["hitnost"]} | " +
                    $"JSON={reader["dodatni_podaci_tekst"]}"
                );
                Console.WriteLine();
            }

            if (brojac == 0)
                Console.WriteLine("(Nema izveštaja sa traženim JSON filterom.)");
        }

        // 4b temp
        private static void TemporalniUpiti4b()
        {
            Console.Write("Unesi broj protokola: ");
            int brojProtokola = int.Parse(Console.ReadLine() ?? "1", CultureInfo.InvariantCulture);

            Console.Write("Unesi referentni trenutak (npr. 2026-12-03 09:50:00+01) ili prazno za punu istoriju: ");
            string? trenutakStr = Console.ReadLine()?.Trim();

            using var conn = new NpgsqlConnection(ConnectionString);
            conn.Open();

            if (string.IsNullOrEmpty(trenutakStr))
            {
                const string sqlIstorija = """
                    SELECT 'TRENUTNO' AS verzija, "brojprotokola", "nazivdijagnoze", "opis", dodatni_podaci::text AS json_txt, vazi_od, vazi_do
                    FROM public."izveštaj"
                    WHERE "brojprotokola" = @broj
                    UNION ALL
                    SELECT 'ISTORIJA (' || tip_dogadjaja || ')', "brojprotokola", "nazivdijagnoze", "opis", dodatni_podaci::text AS json_txt, vazi_od, vazi_do
                    FROM public."izveštaj_istorija"
                    WHERE "brojprotokola" = @broj
                    ORDER BY vazi_od DESC;
                    """;

                using var cmd = new NpgsqlCommand(sqlIstorija, conn);
                cmd.Parameters.AddWithValue("broj", brojProtokola);
                using var reader = cmd.ExecuteReader();

                int brojac = 0;
                while (reader.Read())
                {
                    brojac++;
                    Console.WriteLine(
                        $"{reader["verzija"]} | Protokol={reader["brojprotokola"]} | Dijagnoza={reader["nazivdijagnoze"]} | " +
                        $"Opis={reader["opis"]} | Od={reader["vazi_od"]} | Do={reader["vazi_do"]} | JSON={reader["json_txt"]}"
                    );
                    Console.WriteLine();
                }

                if (brojac == 0)
                    Console.WriteLine("Nema verzija za zadati broj protokola.");
            }
            else
            {
                DateTime trenutakUtc = DateTime.Parse(trenutakStr, CultureInfo.InvariantCulture).ToUniversalTime();
                const string sqlAsOf = """
                    SELECT 'ISTORIJA' AS izvor, h."brojprotokola", h."nazivdijagnoze", h."opis", h.dodatni_podaci::text AS json_txt, h.vazi_od, h.vazi_do
                    FROM public."izveštaj_istorija" h
                    WHERE h."brojprotokola" = @broj
                      AND h.vazi_od <= @trenutak
                      AND @trenutak < h.vazi_do
                    UNION ALL
                    SELECT 'AKTUELNO' AS izvor, i."brojprotokola", i."nazivdijagnoze", i."opis", i.dodatni_podaci::text AS json_txt, i.vazi_od, i.vazi_do
                    FROM public."izveštaj" i
                    WHERE i."brojprotokola" = @broj
                      AND i.vazi_od <= @trenutak
                      AND i.vazi_do IS NULL;
                    """;

                using var cmd = new NpgsqlCommand(sqlAsOf, conn);
                cmd.Parameters.AddWithValue("broj", brojProtokola);
                cmd.Parameters.AddWithValue("trenutak", trenutakUtc);
                using var reader = cmd.ExecuteReader();

                int brojac = 0;
                while (reader.Read())
                {
                    brojac++;
                    Console.WriteLine(
                        $"[{reader["izvor"]}] Protokol={reader["brojprotokola"]} | Dijagnoza={reader["nazivdijagnoze"]} | " +
                        $"Opis={reader["opis"]} | Od={reader["vazi_od"]} | Do={reader["vazi_do"]} | JSON={reader["json_txt"]}"
                    );
                    Console.WriteLine();
                }

                if (brojac == 0)
                    Console.WriteLine("Nema važeće verzije u zadatom trenutku.");
            }
        }
    }
}