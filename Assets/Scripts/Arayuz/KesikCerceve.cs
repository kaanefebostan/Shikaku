using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasRenderer))]
public class KesikCerceve : MaskableGraphic
{
    private const float Kalinlik = 7f;
    private const float ParcaUzunlugu = 22f;
    private const float BoslukUzunlugu = 16f;

    protected override void OnPopulateMesh(VertexHelper cizim)
    {
        cizim.Clear();
        Rect alan = GetPixelAdjustedRect();

        YatayKenar(cizim, alan.xMin, alan.xMax, alan.yMin);
        YatayKenar(cizim, alan.xMin, alan.xMax, alan.yMax - Kalinlik);
        DikeyKenar(cizim, alan.yMin, alan.yMax, alan.xMin);
        DikeyKenar(cizim, alan.yMin, alan.yMax, alan.xMax - Kalinlik);
    }

    private void YatayKenar(VertexHelper cizim, float bas, float son, float y)
    {
        float adim = AdimHesapla(son - bas);
        for (float x = bas; x < son - 1f; x += adim)
            Parca(cizim, x, y, Mathf.Min(x + ParcaUzunlugu, son), y + Kalinlik);
    }

    private void DikeyKenar(VertexHelper cizim, float bas, float son, float x)
    {
        float adim = AdimHesapla(son - bas);
        for (float y = bas; y < son - 1f; y += adim)
            Parca(cizim, x, y, x + Kalinlik, Mathf.Min(y + ParcaUzunlugu, son));
    }

    private static float AdimHesapla(float uzunluk)
    {
        float hareket = uzunluk - ParcaUzunlugu;
        int aralik = Mathf.Max(1, Mathf.RoundToInt(hareket / (ParcaUzunlugu + BoslukUzunlugu)));
        return Mathf.Max(ParcaUzunlugu, hareket / aralik);
    }

    private void Parca(VertexHelper cizim, float x1, float y1, float x2, float y2)
    {
        int ilk = cizim.currentVertCount;
        cizim.AddVert(new Vector3(x1, y1), color, Vector2.zero);
        cizim.AddVert(new Vector3(x1, y2), color, Vector2.zero);
        cizim.AddVert(new Vector3(x2, y2), color, Vector2.zero);
        cizim.AddVert(new Vector3(x2, y1), color, Vector2.zero);
        cizim.AddTriangle(ilk, ilk + 1, ilk + 2);
        cizim.AddTriangle(ilk + 2, ilk + 3, ilk);
    }
}
