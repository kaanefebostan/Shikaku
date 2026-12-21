using UnityEngine;

public class IzgaraCizici
{
    private const float Bosluk = 5f;
    private const float PanelTasmasi = 20f;

    public IzgaraCizici(RectTransform tahta, IzgaraOlcusu olcu, TahtaSekli sekil)
    {
        KatmanCiz("Panel", tahta, olcu, sekil, Renkler.Panel, -PanelTasmasi);
        KatmanCiz("Hucreler", tahta, olcu, sekil, Renkler.BosKare, Bosluk);
    }

    private static void KatmanCiz(string ad, RectTransform tahta, IzgaraOlcusu olcu, TahtaSekli sekil, Color renk, float bosluk)
    {
        RectTransform katman = ArayuzKurucu.Kutu(ad, tahta);
        ArayuzKurucu.Doldur(katman);

        for (int y = 0; y < sekil.Boyut; y++)
        {
            for (int x = 0; x < sekil.Boyut; x++)
            {
                if (!sekil.Var(x, y))
                    continue;

                var hucre = ArayuzKurucu.Resim("Hucre " + x + "," + y, katman, SekilUretici.Dolu(), renk);
                olcu.Yerlestir(hucre.rectTransform, new Dikdortgen(x, y, 1, 1), bosluk);
            }
        }
    }
}
