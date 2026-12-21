using UnityEngine;

public static class ResimOkuyucu
{
    public static Color32[] PikselleriOku(Texture2D kaynak)
    {
        RenderTexture gecici = RenderTexture.GetTemporary(
            kaynak.width, kaynak.height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
        Graphics.Blit(kaynak, gecici);

        RenderTexture onceki = RenderTexture.active;
        RenderTexture.active = gecici;
        var kopya = new Texture2D(kaynak.width, kaynak.height, TextureFormat.RGBA32, false);
        kopya.ReadPixels(new Rect(0, 0, kaynak.width, kaynak.height), 0, 0);
        RenderTexture.active = onceki;
        RenderTexture.ReleaseTemporary(gecici);

        Color32[] pikseller = kopya.GetPixels32();
        Object.Destroy(kopya);
        return pikseller;
    }
}
