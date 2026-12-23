using System.Collections.Generic;

public class TahtaDurumu
{
    private readonly Bulmaca bulmaca;
    private readonly List<Dikdortgen> dikdortgenler = new List<Dikdortgen>();

    public IReadOnlyList<Dikdortgen> Dikdortgenler => dikdortgenler;

    public TahtaDurumu(Bulmaca bulmaca)
    {
        this.bulmaca = bulmaca;
    }

    public bool CizilebilirMi(Dikdortgen aday)
    {
        return bulmaca.Sekil.Sigar(aday)
            && !dikdortgenler.Exists(d => d.Cakisir(aday))
            && !bulmaca.DuvarKeser(aday)
            && !bulmaca.Icindekiler(aday).Exists(bulmaca.GizliMi);
    }

    public void Yerlestir(Dikdortgen yeni)
    {
        dikdortgenler.RemoveAll(eski => eski.Cakisir(yeni));
        dikdortgenler.Add(yeni);
    }

    public bool HucredekiniSil(int x, int y)
    {
        return dikdortgenler.RemoveAll(d => d.Icerir(x, y)) > 0;
    }

    public bool YanlislariSil()
    {
        return dikdortgenler.RemoveAll(d => !bulmaca.DogruMu(d)) > 0;
    }

    public bool BittiMi()
    {
        int kapliAlan = 0;
        foreach (Dikdortgen d in dikdortgenler)
        {
            if (!bulmaca.DogruMu(d))
                return false;
            kapliAlan += d.Alan;
        }
        return kapliAlan == bulmaca.Sekil.HucreSayisi;
    }
}
