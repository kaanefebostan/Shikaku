using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasRenderer))]
public class IsikDalgasi : MaskableGraphic
{
    private const float Gecikme = 0.35f;
    private const float GecisSuresi = 0.8f;
    private const float Kalinlik = 0.14f;
    private const float Parlaklik = 0.75f;

    private TahtaSekli sekil;
    private bool oynuyor;
    private float gecen;

    public void Kur(TahtaSekli yeniSekil)
    {
        sekil = yeniSekil;
        raycastTarget = false;
    }

    public void Oynat()
    {
        gecen = 0f;
        oynuyor = true;
        SetVerticesDirty();
    }

    private void Update()
    {
        if (!oynuyor)
            return;

        gecen += Time.deltaTime;
        oynuyor = gecen < Gecikme + GecisSuresi + Kalinlik;
        SetVerticesDirty();
    }

    protected override void OnPopulateMesh(VertexHelper cizim)
    {
        cizim.Clear();
        if (!oynuyor || sekil == null)
            return;

        for (int y = 0; y < sekil.Boyut; y++)
        {
            for (int x = 0; x < sekil.Boyut; x++)
            {
                float isik = Isik(x, y);
                if (sekil.Var(x, y) && isik > 0f)
                    HucreCiz(cizim, x, y, isik);
            }
        }
    }

    private float Isik(int x, int y)
    {
        float varis = Gecikme + (x + y) / (2f * (sekil.Boyut - 1)) * GecisSuresi;
        return Parlaklik * Mathf.Clamp01(1f - Mathf.Abs(gecen - varis) / Kalinlik);
    }

    private void HucreCiz(VertexHelper cizim, int x, int y, float isik)
    {
        Rect alan = rectTransform.rect;
        float hucre = alan.width / sekil.Boyut;
        float sol = alan.xMin + x * hucre;
        float ust = alan.yMax - y * hucre;
        Color32 renk = Renkler.Saydam(Color.white, isik);

        int ilk = cizim.currentVertCount;
        cizim.AddVert(new Vector3(sol, ust - hucre), renk, Vector2.zero);
        cizim.AddVert(new Vector3(sol, ust), renk, Vector2.zero);
        cizim.AddVert(new Vector3(sol + hucre, ust), renk, Vector2.zero);
        cizim.AddVert(new Vector3(sol + hucre, ust - hucre), renk, Vector2.zero);
        cizim.AddTriangle(ilk, ilk + 1, ilk + 2);
        cizim.AddTriangle(ilk + 2, ilk + 3, ilk);
    }
}
