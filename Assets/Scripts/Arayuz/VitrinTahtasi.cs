using UnityEngine;

public class VitrinTahtasi
{
    private const float Bosluk = 8f;

    private static readonly Dikdortgen[] Parcalar =
    {
        new Dikdortgen(0, 0, 2, 2),
        new Dikdortgen(2, 0, 3, 1),
        new Dikdortgen(4, 1, 1, 4),
        new Dikdortgen(0, 2, 4, 1),
        new Dikdortgen(0, 3, 2, 2)
    };

    private static readonly Color[] ParcaRenkleri =
    {
        new Color32(0xFF, 0x8A, 0x5B, 255),
        new Color32(0xFF, 0xD1, 0x66, 255),
        new Color32(0xC2, 0x57, 0x7A, 255),
        new Color32(0x8E, 0xCA, 0xE6, 255),
        new Color32(0x6A, 0x99, 0x4E, 255)
    };

    public VitrinTahtasi(RectTransform tahta)
    {
        Bulmaca bulmaca = OrnekBulmacalar.Ilk();
        var olcu = new IzgaraOlcusu(tahta, bulmaca.Boyut);
        new IzgaraCizici(tahta, olcu, bulmaca.Sekil);

        RectTransform katman = ArayuzKurucu.Kutu("Parcalar", tahta);
        ArayuzKurucu.Doldur(katman);
        for (int i = 0; i < Parcalar.Length; i++)
        {
            var parca = ArayuzKurucu.Resim("Parca " + i, katman, SekilUretici.Dolu(), ParcaRenkleri[i]);
            olcu.Yerlestir(parca.rectTransform, Parcalar[i], Bosluk);
        }

        new SayiCizici(tahta, olcu, bulmaca).Yenile(Parcalar);
    }
}
