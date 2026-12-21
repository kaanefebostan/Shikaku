public class Ipucu
{
    public readonly int X;
    public readonly int Y;
    public readonly int Sayi;
    public readonly bool Kare;
    public readonly bool Gizli;

    public Ipucu(int x, int y, int sayi, bool kare = false, bool gizli = false)
    {
        X = x;
        Y = y;
        Sayi = sayi;
        Kare = kare;
        Gizli = gizli;
    }
}
