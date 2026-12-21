using System;

public readonly struct Dikdortgen : IEquatable<Dikdortgen>
{
    public readonly int X;
    public readonly int Y;
    public readonly int En;
    public readonly int Boy;

    public int Alan => En * Boy;

    public Dikdortgen(int x, int y, int en, int boy)
    {
        X = x;
        Y = y;
        En = en;
        Boy = boy;
    }

    public static Dikdortgen IkiHucreden(int x1, int y1, int x2, int y2)
    {
        return new Dikdortgen(
            Math.Min(x1, x2),
            Math.Min(y1, y2),
            Math.Abs(x1 - x2) + 1,
            Math.Abs(y1 - y2) + 1);
    }

    public bool Equals(Dikdortgen diger)
    {
        return X == diger.X && Y == diger.Y && En == diger.En && Boy == diger.Boy;
    }

    public override bool Equals(object diger)
    {
        return diger is Dikdortgen d && Equals(d);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(X, Y, En, Boy);
    }

    public bool KareMi => En == Boy;

    public bool Icerir(int x, int y)
    {
        return x >= X && x < X + En && y >= Y && y < Y + Boy;
    }

    public bool Cakisir(Dikdortgen diger)
    {
        return X < diger.X + diger.En && diger.X < X + En
            && Y < diger.Y + diger.Boy && diger.Y < Y + Boy;
    }
}
