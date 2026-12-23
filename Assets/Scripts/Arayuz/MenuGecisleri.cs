using System;
using UnityEngine;

public class MenuGecisleri
{
    private readonly BaslangicEkrani baslangic;
    private readonly AlbumEkrani album;
    private readonly BolumSecmeEkrani bolumler;
    private AyarlarEkrani ayarlar;
    private YeniKuralKarti kuralKarti;

    public event Action OynaBasildi;
    public event Action GunlukBasildi;
    public event Action MeydanBasildi;
    public event Action<int> BolumSecildi;
    public event Action PencereDegisti;

    public bool PencereAcik =>
        album.Acik || bolumler.Acik || (ayarlar != null && ayarlar.Acik) || (kuralKarti != null && kuralKarti.Acik);

    public MenuGecisleri(Sprite oynaButonu, Func<int, Texture2D> hazirResim, Func<int, Texture2D> posterResmi)
    {
        baslangic = new BaslangicEkrani(oynaButonu);
        baslangic.OynaBasildi += () => OynaBasildi?.Invoke();
        baslangic.AlbumBasildi += AlbumuAc;
        album = new AlbumEkrani(hazirResim, posterResmi);
        album.BolumSecildi += sira => BolumSecildi?.Invoke(sira);
        album.Kapandi += PencereyiBildir;
        bolumler = new BolumSecmeEkrani();
        bolumler.BolumSecildi += sira => BolumSecildi?.Invoke(sira);
        bolumler.Kapandi += PencereyiBildir;
        baslangic.BolumlerBasildi += bolumler.Ac;
        baslangic.GunlukBasildi += () => GunlukBasildi?.Invoke();
        baslangic.MeydanBasildi += () => MeydanBasildi?.Invoke();
    }

    public void OyunPencereleriniKur(Titresim titresim)
    {
        ayarlar = new AyarlarEkrani(titresim);
        ayarlar.Kapandi += PencereyiBildir;
        kuralKarti = new YeniKuralKarti(titresim);
        kuralKarti.Kapandi += PencereyiBildir;
    }

    public void AlbumuAc()
    {
        album.Ac();
        PencereDegisti?.Invoke();
    }

    public void AyarlariAc()
    {
        ayarlar.Ac();
        PencereDegisti?.Invoke();
    }

    public void KuralKartiGoster(Bolum bolum)
    {
        kuralKarti.Goster(bolum);
        PencereDegisti?.Invoke();
    }

    public void OyunaGec()
    {
        album.Kapat();
        bolumler.Kapat();
        baslangic.Gizle();
    }

    public void MenuyuGoster()
    {
        baslangic.Goster();
    }

    public bool GeriTusu()
    {
        if (album.Acik)
            album.Geri();
        else if (bolumler.Acik)
            bolumler.Kapat();
        else if (ayarlar != null && ayarlar.Acik)
            ayarlar.Kapat();
        else if (kuralKarti != null && kuralKarti.Acik)
            kuralKarti.Kapat();
        else
            return false;
        return true;
    }

    private void PencereyiBildir()
    {
        PencereDegisti?.Invoke();
    }
}
