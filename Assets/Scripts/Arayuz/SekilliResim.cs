using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasRenderer))]
public class SekilliResim : MaskableGraphic
{
    private Texture2D doku;
    private IReadOnlyList<Rect> parcalar = new Rect[0];

    public override Texture mainTexture => doku != null ? doku : base.mainTexture;

    public void Kur(Texture2D yeniDoku, IReadOnlyList<Rect> yeniParcalar)
    {
        doku = yeniDoku;
        parcalar = yeniParcalar;
        SetAllDirty();
    }

    protected override void OnPopulateMesh(VertexHelper cizim)
    {
        cizim.Clear();
        Rect alan = rectTransform.rect;
        foreach (Rect parca in parcalar)
            ParcaCiz(cizim, alan, parca);
    }

    private void ParcaCiz(VertexHelper cizim, Rect alan, Rect parca)
    {
        int ilk = cizim.currentVertCount;
        KoseEkle(cizim, alan, parca.xMin, parca.yMin);
        KoseEkle(cizim, alan, parca.xMin, parca.yMax);
        KoseEkle(cizim, alan, parca.xMax, parca.yMax);
        KoseEkle(cizim, alan, parca.xMax, parca.yMin);
        cizim.AddTriangle(ilk, ilk + 1, ilk + 2);
        cizim.AddTriangle(ilk + 2, ilk + 3, ilk);
    }

    private void KoseEkle(VertexHelper cizim, Rect alan, float u, float v)
    {
        var konum = new Vector3(alan.xMin + u * alan.width, alan.yMin + v * alan.height);
        cizim.AddVert(konum, color, new Vector2(u, v));
    }
}
