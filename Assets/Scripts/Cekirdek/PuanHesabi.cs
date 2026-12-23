using System;

public class PuanHesabi
{
    private const int AlanCarpani = 10;
    private const double SeriOrani = 0.25;
    private const int EnBuyukSeri = 5;
    private const int HataCezasi = 20;
    private const int Hatasiz = 100;
    private const double HucreBasinaSaniye = 2.4;
    private const double SaniyeBasinaPuan = 4;

    private int taban;
    private int seriBonusu;
    private int ceza;
    private int hataSayisi;
    private bool ipucuKullanildi;

    public int Puan => taban + seriBonusu - ceza;

    public int Dogru(int alan, int seri)
    {
        int temel = AlanCarpani * alan;
        double carpan = 1 + SeriOrani * (Math.Min(Math.Max(seri, 1), EnBuyukSeri) - 1);
        int kazanc = (int)Math.Round(temel * carpan, MidpointRounding.AwayFromZero);
        taban += temel;
        seriBonusu += kazanc - temel;
        return kazanc;
    }

    public int Yanlis()
    {
        hataSayisi++;
        int dusen = Math.Min(HataCezasi, Puan);
        ceza += dusen;
        return dusen;
    }

    public void IpucuKullan()
    {
        ipucuKullanildi = true;
    }

    public BitisPuani Bitir(int hucreSayisi, double saniye)
    {
        int sure = (int)Math.Max(0, Math.Round((hucreSayisi * HucreBasinaSaniye - saniye) * SaniyeBasinaPuan,
            MidpointRounding.AwayFromZero));
        return new BitisPuani(taban, seriBonusu, ceza, sure, hataSayisi == 0 && !ipucuKullanildi ? Hatasiz : 0);
    }
}
