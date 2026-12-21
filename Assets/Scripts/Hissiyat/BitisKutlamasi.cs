using System;
using System.Collections;
using UnityEngine;

public class BitisKutlamasi : MonoBehaviour
{
    private const float ResimGecikmesi = 0.2f;
    private const float KonfetiGecikmesi = 0.15f;
    private const float SonucGecikmesi = 1.75f;
    private const float Sarsinti = 20f;

    private Sallanma sallanma;
    private Konfeti konfeti;
    private Titresim titresim;

    public void Kur(Sallanma yeniSallanma, Konfeti yeniKonfeti, Titresim yeniTitresim)
    {
        sallanma = yeniSallanma;
        konfeti = yeniKonfeti;
        titresim = yeniTitresim;
    }

    public void Oynat(BitisResmi resim, IsikDalgasi dalga, Action bitince)
    {
        StartCoroutine(Sira(resim, dalga, bitince));
    }

    private IEnumerator Sira(BitisResmi resim, IsikDalgasi dalga, Action bitince)
    {
        dalga.Oynat();
        yield return new WaitForSeconds(ResimGecikmesi);
        resim.Ac();
        yield return new WaitForSeconds(KonfetiGecikmesi);
        konfeti.Patlat();
        titresim.Titret(TitresimTuru.Bitis);
        sallanma.Salla(Sarsinti);
        yield return new WaitForSeconds(SonucGecikmesi);
        bitince();
    }
}
