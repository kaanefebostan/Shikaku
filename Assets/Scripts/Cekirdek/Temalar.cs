public static class Temalar
{
    public const int TemaBoyu = 10;
    private static readonly string[] Adlar = { "Deniz", "Şehir", "Uzay" };

    public static int Grup(int sira)
    {
        return sira / TemaBoyu;
    }

    public static int IlkSira(int grup)
    {
        return grup * TemaBoyu;
    }

    public static string Ad(int grup)
    {
        string ad = Adlar[grup % Adlar.Length];
        int tur = grup / Adlar.Length;
        return tur == 0 ? ad : ad + " " + (tur + 1);
    }
}
