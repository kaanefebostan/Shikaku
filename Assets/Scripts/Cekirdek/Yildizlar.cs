using System;

[Flags]
public enum Yildizlar
{
    Yok = 0,
    Bitti = 1,
    Hatasiz = 2,
    Hizli = 4,
    Hepsi = Bitti | Hatasiz | Hizli
}
