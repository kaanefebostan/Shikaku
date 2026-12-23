public static class TemaKaydi
{
    public static int Biten(int grup)
    {
        int adet = 0;
        int ilk = Temalar.IlkSira(grup);
        for (int sira = ilk; sira < ilk + Temalar.TemaBoyu; sira++)
        {
            if (IlerlemeKaydi.BittiMi(sira))
                adet++;
        }
        return adet;
    }

    public static bool TamamMi(int grup)
    {
        return Biten(grup) == Temalar.TemaBoyu;
    }
}
