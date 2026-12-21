using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class TahtaKontrol : MonoBehaviour
{
    private IzgaraOlcusu olcu;
    private Vector2Int baslangic;
    private Vector2Int bitis;
    private bool ciziyor;
    private bool hareketEtti;

    public event Action<Dikdortgen> SecimDegisti;
    public event Action<Dikdortgen> SecimBitti;
    public event Action<Vector2Int> HucreyeDokunuldu;
    public event Action SecimKapandi;

    public void Kur(IzgaraOlcusu yeniOlcu)
    {
        olcu = yeniOlcu;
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
        ciziyor = true;
        hareketEtti = false;
        baslangic = hucre;
        bitis = hucre;
        SecimDegisti?.Invoke(Secim());
    }

    private void Surukle(Vector2Int hucre)
    {
        if (hucre == bitis)
            return;

        bitis = hucre;
        hareketEtti = true;
        SecimDegisti?.Invoke(Secim());
    }

    private void Birak()
    {
        ciziyor = false;
        SecimKapandi?.Invoke();

        if (hareketEtti)
            SecimBitti?.Invoke(Secim());
        else
            HucreyeDokunuldu?.Invoke(baslangic);
    }

    private Dikdortgen Secim()
    {
        return Dikdortgen.IkiHucreden(baslangic.x, baslangic.y, bitis.x, bitis.y);
    }
}
