internal class Tour
{
    public required string Nev { get; set; }
    public required string Hegyseg { get; set; }
    public DateTime Datum { get; set; }
    public float Tav_km { get; set; }
    public int Szint_m { get; set; }

    public int Letszam { get; set; }

    public required string Vezeto { get; set; }

    public override string ToString() =>
        $"\tNév: {Nev}\n" +
        $"\tHegyseg: {Hegyseg}\n" +
        $"\tDátum: {Datum}\n" +
        $"\tTávolság (km): {Tav_km:0.0}\n" +
        $"\tSzint (m): {Szint_m}\n" +
        $"\tLétszám: {Letszam}\n" +
        $"\tVezető: {Vezeto}\n";
}

