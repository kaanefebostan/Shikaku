using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class TahtaKontrol : MonoBehaviour
{
    private IzgaraOlcusu olcu;
    private TahtaSekli sekil;
    private Vector2Int baslangic;
    private Dikdortgen secim;
    private bool ciziyor;
    private bool secimDegisti;
    private bool parmakAyrildi;

    public event Action SecimBasladi;
    public event Action<Dikdortgen> SecimDegisti;
    public event Action<Dikdortgen> SecimBitti;
    public event Action<Vector2Int> HucreyeDokunuldu;
    public event Action SecimKapandi;

    public void Kur(IzgaraOlcusu yeniOlcu, TahtaSekli yeniSekil)
    {
        olcu = yeniOlcu;
        sekil = yeniSekil;
    }

    private void Update()
    {
        Pointer isaretci = Pointer.current;
        if (olcu == null || isaretci == null)
            return;

        Vector2 konum = isaretci.position.ReadValue();

        if (!ciziyor && isaretci.press.wasPressedThisFrame && olcu.TahtaninIcinde(konum))
            Basla(olcu.HucreBul(konum));

        if (!ciziyor)
            return;

        Surukle(olcu.HucreBul(konum));

        if (!isaretci.press.isPressed)
            Birak();
    }

    private void OnApplicationFocus(bool odakta)
    {
        if (odakta || !ciziyor)
            return;

        ciziyor = false;
        SecimKapandi?.Invoke();
    }

    private void Basla(Vector2Int hucre)
    {
        if (!sekil.Var(hucre.x, hucre.y))
            return;

        ciziyor = true;
        secimDegisti = false;
        parmakAyrildi = false;
        baslangic = hucre;
        secim = new Dikdortgen(hucre.x, hucre.y, 1, 1);
        SecimBasladi?.Invoke();
        SecimDegisti?.Invoke(secim);
    }

    private void Surukle(Vector2Int hucre)
    {
        if (hucre != baslangic)
            parmakAyrildi = true;

        Dikdortgen yeni = SecimSinirlayici.Sinirla(sekil, baslangic.x, baslangic.y, hucre.x, hucre.y);
        if (yeni.Equals(secim))
            return;

        secim = yeni;
        secimDegisti = true;
        SecimDegisti?.Invoke(secim);
    }

    private void Birak()
    {
        ciziyor = false;
        SecimKapandi?.Invoke();

        if (secimDegisti)
            SecimBitti?.Invoke(secim);
        else if (!parmakAyrildi)
            HucreyeDokunuldu?.Invoke(baslangic);
    }
}
