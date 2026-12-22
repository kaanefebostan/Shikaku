using System.Threading.Tasks;

public static class BolumHazirlayici
{
    public static void ArkadaHazirla(int sira)
    {
        if (sira < BolumListesi.Hepsi.Count)
            return;

        Task.Run(() => BolumListesi.Al(sira));
    }
}
