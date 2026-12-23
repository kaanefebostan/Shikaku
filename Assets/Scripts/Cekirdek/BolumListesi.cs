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
        new Bolum(Sekiller.Simit6, 10224, 2),
        new Bolum(Sekiller.Kalp7, 13634),
        new Bolum(Sekiller.Kare6, 12376, 2),
        new Bolum(Sekiller.Arti7, 13006),
        new Bolum(Sekiller.Ev7, 15422, 0, 1),
        new Bolum(Sekiller.Kare6, 15726, 2),
        new Bolum(Sekiller.Simit7, 16145, 2),
        new Bolum(Sekiller.Kalp8, 17641, 0, 2),
        new Bolum(Sekiller.Kare7, 18829, 3),
        new Bolum(Sekiller.Hayalet8, 21190, 0, 2),
        new Bolum(Sekiller.KumSaati8, 20181, 0, 0, true),
        new Bolum(Sekiller.Kare7, 21729, 0, 2),
        new Bolum(Sekiller.Yuvarlak8, 29558, 2),
        new Bolum(Sekiller.Simit8, 23579, 0, 2),
        new Bolum(Sekiller.Kare8, 25474, 3),
        new Bolum(Sekiller.Kalp8, 36486, 0, 2),
        new Bolum(Sekiller.Hayalet8, 26597, 0, 2),
        new Bolum(Sekiller.Kare7, 33005, 0, 0, true),
        new Bolum(Sekiller.KumSaati8, 30692, 0, 2),
        new Bolum(Sekiller.Yuvarlak8, 34884, 0, 2),
        new Bolum(Sekiller.Kare8, 35099, 3, 2),
    };

    public static Bolum Al(int sira)
    {
        return sira < Hepsi.Count ? Hepsi[sira] : SonsuzBolumler.Al(sira);
    }
}
