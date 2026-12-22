using UnityEngine;

public class ParcacikSacici
{
    private const float Yercekimi = 1620f;
    private const float EnAzHiz = 300f;
    private const float EnCokHiz = 1050f;
    private const float YukariItis = 300f;
    private const float EnKucukYaricap = 5f;
    private const float EnBuyukYaricap = 12.5f;
    private const float BeyazOrani = 0.25f;

    private readonly ParcacikKatmani katman;
    private readonly IzgaraOlcusu olcu;
    private readonly BolumResmi resim;
    private readonly System.Random rastgele = new System.Random();

    public ParcacikSacici(RectTransform tahta, IzgaraOlcusu olcu, BolumResmi resim)
    {
        this.olcu = olcu;
        this.resim = resim;
        katman = ArayuzKurucu.Kutu("Parcaciklar", tahta).gameObject.AddComponent<ParcacikKatmani>();
        katman.Kur(SekilUretici.Daire().texture, Yercekimi, 1f);
        ArayuzKurucu.Doldur(katman.rectTransform);
        ArayuzKurucu.AltTuval(katman);
    }

    public void Sac(Dikdortgen d, int adet)
    {
        Vector2 merkez = olcu.Merkez(d);
        for (int i = 0; i < adet; i++)
            katman.Ekle(Olustur(d, merkez));
    }

    private Parcacik Olustur(Dikdortgen d, Vector2 merkez)
    {
        float aci = Aralik(0f, Mathf.PI * 2f);
        float hiz = Aralik(EnAzHiz, EnCokHiz);
        bool beyaz = rastgele.NextDouble() < BeyazOrani;

        return new Parcacik
        {
            Konum = merkez,
            Hiz = new Vector2(Mathf.Cos(aci) * hiz, Mathf.Sin(aci) * hiz + YukariItis),
            Yaricap = Aralik(EnKucukYaricap, EnBuyukYaricap),
            Omur = 1f,
            Renk = beyaz ? (Color32)Color.white : resim.RastgeleRenk(d, rastgele)
        };
    }

    private float Aralik(float enAz, float enCok)
    {
        return enAz + (float)rastgele.NextDouble() * (enCok - enAz);
    }
}
