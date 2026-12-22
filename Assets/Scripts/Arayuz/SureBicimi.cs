public static class SureBicimi
{
    public static string Yaz(float saniye)
    {
        int toplam = (int)saniye;
        return toplam / 60 + ":" + (toplam % 60).ToString("00");
    }
}
