using UnityEngine;

public class OyunYoneticisi : MonoBehaviour
{
    private Bulmaca bulmaca;
    private TahtaDurumu durum;
    private OyunEkrani ekran;
    private DikdortgenCizici dikdortgenCizici;
    private SayiCizici sayiCizici;
    private SecimCizici secimCizici;
    private TahtaKontrol kontrol;

    private void Start()
    {
        bulmaca = OrnekBulmacalar.Ilk();
        durum = new TahtaDurumu(bulmaca);
        ekran = new OyunEkrani();

        var olcu = new IzgaraOlcusu(ekran.Tahta, bulmaca.Boyut);
        new IzgaraCizici(ekran.Tahta, olcu);
        dikdortgenCizici = new DikdortgenCizici(ekran.Tahta, olcu, bulmaca);
        sayiCizici = new SayiCizici(ekran.Tahta, olcu, bulmaca);
        secimCizici = new SecimCizici(ekran.Tahta, olcu, bulmaca);

        kontrol = ekran.Tahta.gameObject.AddComponent<TahtaKontrol>();
        kontrol.Kur(olcu);
        kontrol.SecimDegisti += SecimiGoster;
        kontrol.SecimKapandi += SecimiGizle;
        kontrol.SecimBitti += Yerlestir;
        kontrol.HucreyeDokunuldu += HucreyeDokun;
    }

    private void SecimiGoster(Dikdortgen secim)
    {
        secimCizici.Goster(secim);
        if (bulmaca.DogruMu(secim))
            sayiCizici.Vurgula(secim);
        else
            sayiCizici.VurguyuKaldir();
    }

    private void SecimiGizle()
    {
        secimCizici.Gizle();
        sayiCizici.VurguyuKaldir();
    }

    private void HucreyeDokun(Vector2Int hucre)
    {
        if (durum.HucredekiniSil(hucre.x, hucre.y))
        {
            dikdortgenCizici.Yenile(durum.Dikdortgenler);
            return;
        }

        var tekHucre = new Dikdortgen(hucre.x, hucre.y, 1, 1);
        if (bulmaca.DogruMu(tekHucre))
            Yerlestir(tekHucre);
    }

    private void Yerlestir(Dikdortgen yeni)
    {
        durum.Yerlestir(yeni);
        dikdortgenCizici.Yenile(durum.Dikdortgenler);

        if (durum.BittiMi())
        {
            kontrol.enabled = false;
            ekran.KazanmayiGoster();
        }
    }
}
