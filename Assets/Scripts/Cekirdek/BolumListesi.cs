using System.Collections.Generic;

public static class BolumListesi
{
    public static readonly IReadOnlyList<Bolum> Hepsi = new[]
    {
        new Bolum(Sekiller.Kare5, 1047),
        new Bolum(Sekiller.Kare5, 2031),
        new Bolum(Sekiller.Yuvarlak5, 3003),
        new Bolum(Sekiller.Simit5, 4073),
        new Bolum(Sekiller.Kare5, 5071),
        new Bolum(Sekiller.Arti6, 6001),
        new Bolum(Sekiller.Elmas6, 7059),
        new Bolum(Sekiller.Merdiven6, 8019, 1),
        new Bolum(Sekiller.Kare6, 9162, 2),
        new Bolum(Sekiller.Simit6, 10128, 2),
        new Bolum(Sekiller.Kalp7, 13634),
        new Bolum(Sekiller.Kare6, 12225, 2),
        new Bolum(Sekiller.Arti7, 13006),
        new Bolum(Sekiller.Ev7, 14699, 0, 1),
        new Bolum(Sekiller.Kare6, 15726, 2),
        new Bolum(Sekiller.Simit7, 16145, 2),
        new Bolum(Sekiller.Kalp8, 17516, 0, 2),
        new Bolum(Sekiller.Kare7, 18605, 3),
        new Bolum(Sekiller.Hayalet8, 21190, 0, 2),
        new Bolum(Sekiller.KumSaati8, 21137, 3),
        new Bolum(Sekiller.Kare7, 21599, 0, 2),
        new Bolum(Sekiller.Yuvarlak8, 25804, 2),
        new Bolum(Sekiller.Simit8, 23537, 0, 2),
        new Bolum(Sekiller.Kare8, 25168, 3),
        new Bolum(Sekiller.Kalp8, 29607, 0, 2),
        new Bolum(Sekiller.Hayalet8, 26597, 0, 2),
        new Bolum(Sekiller.Kare7, 30556, 3),
        new Bolum(Sekiller.KumSaati8, 29702, 0, 2),
        new Bolum(Sekiller.Yuvarlak8, 34017, 0, 2),
        new Bolum(Sekiller.Kare8, 32086, 3, 2),
    };

    public static Bolum Al(int sira)
    {
        return sira < Hepsi.Count ? Hepsi[sira] : SonsuzBolumler.Al(sira);
    }
}
