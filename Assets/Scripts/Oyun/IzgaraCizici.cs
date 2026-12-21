using UnityEngine;

public class IzgaraCizici
{
    private const float Bosluk = 5f;

    public IzgaraCizici(RectTransform tahta, IzgaraOlcusu olcu)
    {
        RectTransform katman = ArayuzKurucu.Kutu("Hucreler", tahta);
        ArayuzKurucu.Doldur(katman);

        for (int y = 0; y < olcu.Boyut; y++)
        {
            for (int x = 0; x < olcu.Boyut; x++)
            {
                var hucre = ArayuzKurucu.Resim("Hucre " + x + "," + y, katman, SekilUretici.Dolu(), Renkler.BosKare);
                olcu.Yerlestir(hucre.rectTransform, new Dikdortgen(x, y, 1, 1), Bosluk);
            }
        }
    }
}
