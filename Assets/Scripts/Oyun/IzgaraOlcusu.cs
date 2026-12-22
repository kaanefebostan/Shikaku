using UnityEngine;

public class IzgaraOlcusu
{
    private readonly RectTransform tahta;

    public int Boyut { get; }
    public float HucreBoyu => tahta.rect.width / Boyut;
    public float TahtaBoyu => tahta.rect.width;

    public IzgaraOlcusu(RectTransform tahta, int boyut)
    {
        this.tahta = tahta;
        Boyut = boyut;
    }

    public void Yerlestir(RectTransform kutu, Dikdortgen alan, float bosluk)
    {
        kutu.anchorMin = new Vector2(0f, 1f);
        kutu.anchorMax = new Vector2(0f, 1f);
        kutu.pivot = new Vector2(0.5f, 0.5f);
        kutu.anchoredPosition = Konum(alan);
        kutu.sizeDelta = Olcu(alan, bosluk);
    }

    public Vector2 Konum(Dikdortgen alan)
    {
        return new Vector2((alan.X + alan.En / 2f) * HucreBoyu, -(alan.Y + alan.Boy / 2f) * HucreBoyu);
    }

    public Vector2 Olcu(Dikdortgen alan, float bosluk)
    {
        return new Vector2(alan.En * HucreBoyu - 2f * bosluk, alan.Boy * HucreBoyu - 2f * bosluk);
    }

    public Vector2 Merkez(Dikdortgen d)
    {
        return new Vector2(
            tahta.rect.xMin + (d.X + d.En / 2f) * HucreBoyu,
            tahta.rect.yMax - (d.Y + d.Boy / 2f) * HucreBoyu);
    }

    public bool TahtaninIcinde(Vector2 ekranNoktasi)
    {
        return RectTransformUtility.RectangleContainsScreenPoint(tahta, ekranNoktasi, null);
    }

    public Vector2Int HucreBul(Vector2 ekranNoktasi)
    {
        RectTransformUtility.ScreenPointToLocalPointInRectangle(tahta, ekranNoktasi, null, out Vector2 nokta);
        int x = Mathf.FloorToInt((nokta.x - tahta.rect.xMin) / HucreBoyu);
        int y = Mathf.FloorToInt((tahta.rect.yMax - nokta.y) / HucreBoyu);
        return new Vector2Int(Mathf.Clamp(x, 0, Boyut - 1), Mathf.Clamp(y, 0, Boyut - 1));
    }
}
