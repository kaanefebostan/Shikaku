using UnityEngine;

public class SesCalici : MonoBehaviour
{
    private const float Ses = 0.8f;

    private AudioSource kaynak;
    private AudioClip[] sesler;

    public void Kur(Titresim titresim, AudioClip[] turSesleri)
    {
        sesler = turSesleri;
        kaynak = gameObject.AddComponent<AudioSource>();
        kaynak.playOnAwake = false;
        titresim.Istendi += Cal;
    }

    private void Cal(TitresimTuru tur)
    {
        int sira = (int)tur;
        if (!AyarKaydi.SesAcik || sira >= sesler.Length || sesler[sira] == null)
            return;

        kaynak.PlayOneShot(sesler[sira], Ses);
    }
}
