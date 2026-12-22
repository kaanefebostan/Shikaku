using System;
using System.Collections.Generic;

public class Titresim
{
    public const float VarsayilanSiddet = 0.6f;

    private readonly AndroidTitresim android = new AndroidTitresim();
    private readonly HashSet<TitresimTuru> kapaliTurler = new HashSet<TitresimTuru>();

    public float Siddet { get; set; } = VarsayilanSiddet;
    public bool TelefondaVar => android.Var;
    public bool GucAyarlanabilir => android.GucAyarlanabilir;

    public event Action<TitresimTuru, float> Titredi;
    public event Action<TitresimTuru> Istendi;

    public bool TurAcik(TitresimTuru tur)
    {
        return !kapaliTurler.Contains(tur);
    }

    public void TuruAyarla(TitresimTuru tur, bool acik)
    {
        if (acik)
            kapaliTurler.Remove(tur);
        else
            kapaliTurler.Add(tur);
    }

    public void Titret(TitresimTuru tur)
    {
        Istendi?.Invoke(tur);
        if (TurAcik(tur))
            Dene(tur);
    }

    public void Dene(TitresimTuru tur)
    {
        if (Siddet <= 0f)
            return;

        android.Titret(TitresimDeseni.Olustur(tur, Siddet, android.GucAyarlanabilir));
        Titredi?.Invoke(tur, Siddet);
    }
}
