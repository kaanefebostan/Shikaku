using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasRenderer))]
public class ParcacikKatmani : MaskableGraphic
{
    private const float KareHizi = 60f;
    private const float YatayKalanOran = 0.98f;
    private const float SonmeHizi = 1.2f;

    private readonly List<Parcacik> parcaciklar = new List<Parcacik>();
    private Texture doku;
    private float yercekimi;
    private float enOrani = 1f;

    public override Texture mainTexture => doku != null ? doku : base.mainTexture;

    public void Kur(Texture yeniDoku, float yeniYercekimi, float yeniEnOrani)
    {
        doku = yeniDoku;
        yercekimi = yeniYercekimi;
        enOrani = yeniEnOrani;
        raycastTarget = false;
        SetMaterialDirty();
    }

    public void Ekle(Parcacik yeni)
    {
        parcaciklar.Add(yeni);
        SetVerticesDirty();
    }

    private void Update()
    {
        if (parcaciklar.Count == 0)
            return;

        float yatayOran = Mathf.Pow(YatayKalanOran, Time.deltaTime * KareHizi);
        for (int i = 0; i < parcaciklar.Count; i++)
            parcaciklar[i] = Ilerlet(parcaciklar[i], Time.deltaTime, yatayOran);

        parcaciklar.RemoveAll(p => p.Omur <= 0f);
        SetVerticesDirty();
    }

    protected override void OnPopulateMesh(VertexHelper cizim)
    {
        cizim.Clear();
        foreach (Parcacik p in parcaciklar)
            Ciz(cizim, p);
    }

    private Parcacik Ilerlet(Parcacik p, float sure, float yatayOran)
    {
        p.Konum += p.Hiz * sure;
        p.Hiz.x *= yatayOran;
        p.Hiz.y -= yercekimi * sure;
        p.Omur -= SonmeHizi * sure;
        return p;
    }

    private void Ciz(VertexHelper cizim, Parcacik p)
    {
        Color32 renk = p.Renk;
        renk.a = (byte)(255f * Mathf.Clamp01(p.Omur));

        float yariEn = p.Yaricap * enOrani;
        int ilk = cizim.currentVertCount;
        cizim.AddVert(p.Konum + new Vector2(-yariEn, -p.Yaricap), renk, new Vector2(0f, 0f));
        cizim.AddVert(p.Konum + new Vector2(-yariEn, p.Yaricap), renk, new Vector2(0f, 1f));
        cizim.AddVert(p.Konum + new Vector2(yariEn, p.Yaricap), renk, new Vector2(1f, 1f));
        cizim.AddVert(p.Konum + new Vector2(yariEn, -p.Yaricap), renk, new Vector2(1f, 0f));
        cizim.AddTriangle(ilk, ilk + 1, ilk + 2);
        cizim.AddTriangle(ilk + 2, ilk + 3, ilk);
    }
}
