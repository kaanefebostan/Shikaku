using System;

public readonly struct Duvar : IEquatable<Duvar>
{
    public readonly int X;
    public readonly int Y;
    public readonly bool Dikey;

    public Duvar(int x, int y, bool dikey)
    {
        X = x;
        Y = y;
        Dikey = dikey;
    }

    public bool Keser(Dikdortgen d)
    {
        if (Dikey)
            return X >= d.X && X + 1 < d.X + d.En && Y >= d.Y && Y < d.Y + d.Boy;
        return Y >= d.Y && Y + 1 < d.Y + d.Boy && X >= d.X && X < d.X + d.En;
    }

    public bool Equals(Duvar diger)
    {
        return X == diger.X && Y == diger.Y && Dikey == diger.Dikey;
    }

    public override bool Equals(object diger)
    {
        return diger is Duvar d && Equals(d);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(X, Y, Dikey);
    }
}
