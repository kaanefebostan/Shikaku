public class BolumSayaci
{
    private readonly OyunEkrani ekran;
    private PuanHesabi hesap = new PuanHesabi();
    private bool calisiyor;

    public float Sure { get; private set; }

    public BolumSayaci(OyunEkrani ekran)
    {
        this.ekran = ekran;
    }

    public void Sifirla()
    {
        hesap = new PuanHesabi();
        Sure = 0f;
        calisiyor = false;
        ekran.PuaniGoster(0, false);
        ekran.SureyiGoster(0f);
    }

    public void Baslat()
    {
        calisiyor = true;
    }

    public void Ilerle(float gecen)
    {
        if (!calisiyor)
            return;

        Sure += gecen;
        ekran.SureyiGoster(Sure);
    }

    public int Dogru(int alan, int seri)
    {
        int kazanc = hesap.Dogru(alan, seri);
        ekran.PuaniGoster(hesap.Puan, true);
        return kazanc;
    }

    public int Yanlis()
    {
        int dusen = hesap.Yanlis();
        if (dusen > 0)
            ekran.PuaniGoster(hesap.Puan, true);
        return dusen;
    }

    public void IpucuKullan()
    {
        hesap.IpucuKullan();
    }

    public BitisPuani Bitir(int hucreSayisi)
    {
        calisiyor = false;
        return hesap.Bitir(hucreSayisi, Sure);
    }
}
