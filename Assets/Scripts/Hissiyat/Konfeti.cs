using UnityEngine;

public class Konfeti
{
    private const int Adet = 110;
    private const float Yercekimi = 540f;
    private const float EnOrani = 1.6f;
    private const float YanHiz = 225f;
    private const float EnAzDusme = 150f;
    private const float EnCokDusme = 750f;
    private const float EnKucukBoy = 4f;
    private const float EnBuyukBoy = 9f;
    private const float Omur = 2.6f;
    private const float UstPay = 25f;

    private static readonly Color32[] KonfetiRenkleri =
    {
        new Color32(0x7C, 0xF5, 0xB0, 255),
        new Color32(0xFF, 0xCF, 0x5C, 255),
        new Color32(0x7A, 0xA2, 0xFF, 255),
        new Color32(0xFF, 0x8F, 0xAB, 255),
        new Color32(0xFF, 0xFF, 0xFF, 255)
    };

    private readonly ParcacikKatmani katman;
    private readonly System.Random rastgele = new System.Random();

    public Konfeti(Transform ust)
    {
        katman = ArayuzKurucu.Kutu("Konfeti", ust).gameObject.AddComponent<ParcacikKatmani>();
        katman.Kur(Texture2D.whiteTexture, Yercekimi, EnOrani);
        ArayuzKurucu.Doldur(katman.rectTransform);
        ArayuzKurucu.AltTuval(katman);
    }

    public void Patlat()
    {
        Rect alan = katman.rectTransform.rect;
        for (int i = 0; i < Adet; i++)
        {
            katman.Ekle(new Parcacik
            {
                Konum = new Vector2(Aralik(alan.xMin, alan.xMax), alan.yMax + UstPay),
                Hiz = new Vector2(Aralik(-YanHiz, YanHiz), -Aralik(EnAzDusme, EnCokDusme)),
                Yaricap = Aralik(EnKucukBoy, EnBuyukBoy),
                Omur = Omur,
                Renk = KonfetiRenkleri[i % KonfetiRenkleri.Length]
            });
        }
    }

    private float Aralik(float enAz, float enCok)
    {
        return enAz + (float)rastgele.NextDouble() * (enCok - enAz);
    }
}
