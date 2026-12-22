using System.Collections.Generic;
using UnityEngine;

public class GuvenliAlan : MonoBehaviour
{
    private const float ReferansEn = 1080f;
    private const float ReferansBoy = 1920f;
    private static readonly HashSet<string> TamEkranKalanlar = new HashSet<string> { "ArkaPlan", "Karartma" };

    private RectTransform alan;
    private Rect sonGuvenli;
    private Vector2 sonEkran;
    private Vector2 sonBoyut;

    public static Transform Uygula(Transform tuval)
    {
        RectTransform alan = ArayuzKurucu.Kutu("Guvenli", tuval);
        var cocuklar = new List<Transform>();
        foreach (Transform cocuk in tuval)
        {
            if (cocuk != alan && !TamEkranKalanlar.Contains(cocuk.name))
                cocuklar.Add(cocuk);
        }
        foreach (Transform cocuk in cocuklar)
            cocuk.SetParent(alan, false);

        var guvenli = alan.gameObject.AddComponent<GuvenliAlan>();
        guvenli.alan = alan;
        guvenli.Yenile();
        return alan;
    }

    private void LateUpdate()
    {
        if (Screen.safeArea != sonGuvenli || new Vector2(Screen.width, Screen.height) != sonEkran)
            Yenile();
        if (alan.rect.size != sonBoyut)
            Olcekle();
    }

    private void Yenile()
    {
        sonGuvenli = Screen.safeArea;
        sonEkran = new Vector2(Screen.width, Screen.height);
        if (Screen.width <= 0 || Screen.height <= 0)
            return;

        alan.anchorMin = new Vector2(sonGuvenli.xMin / Screen.width, sonGuvenli.yMin / Screen.height);
        alan.anchorMax = new Vector2(sonGuvenli.xMax / Screen.width, sonGuvenli.yMax / Screen.height);
        alan.offsetMin = Vector2.zero;
        alan.offsetMax = Vector2.zero;

        Olcekle();
    }

    private void Olcekle()
    {
        sonBoyut = alan.rect.size;
        float olcek = Mathf.Min(1f, sonBoyut.x / ReferansEn, sonBoyut.y / ReferansBoy);
        alan.localScale = olcek > 0f ? Vector3.one * olcek : Vector3.one;
    }
}
