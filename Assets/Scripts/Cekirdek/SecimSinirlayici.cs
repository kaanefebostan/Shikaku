using System;

public static class SecimSinirlayici
{
    public static Dikdortgen Sinirla(Func<Dikdortgen, bool> cizilebilirMi, int basX, int basY, int hedefX, int hedefY)
    {
        var enIyi = new Dikdortgen(basX, basY, 1, 1);
        int enKisaMesafe = Math.Abs(hedefX - basX) + Math.Abs(hedefY - basY);
        int yonX = hedefX < basX ? -1 : 1;
        int yonY = hedefY < basY ? -1 : 1;

        for (int y = basY; y != hedefY + yonY; y += yonY)
        {
            for (int x = basX; x != hedefX + yonX; x += yonX)
            {
                Dikdortgen aday = Dikdortgen.IkiHucreden(basX, basY, x, y);
                if (!cizilebilirMi(aday))
                    break;

                int mesafe = Math.Abs(hedefX - x) + Math.Abs(hedefY - y);
                bool dahaYakin = mesafe < enKisaMesafe;
                bool dahaBuyuk = mesafe == enKisaMesafe && aday.Alan > enIyi.Alan;
                if (dahaYakin || dahaBuyuk)
                {
                    enIyi = aday;
                    enKisaMesafe = mesafe;
                }
            }
        }
        return enIyi;
    }
}
