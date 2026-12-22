public class BitisPuani
{
    public readonly int Taban;
    public readonly int SeriBonusu;
    public readonly int Ceza;
    public readonly int SureBonusu;
    public readonly int HatasizBonusu;

    public bool Hatasiz => HatasizBonusu > 0;
    public int Toplam => Taban + SeriBonusu - Ceza + SureBonusu + HatasizBonusu;

    public BitisPuani(int taban, int seriBonusu, int ceza, int sureBonusu, int hatasizBonusu)
    {
        Taban = taban;
        SeriBonusu = seriBonusu;
        Ceza = ceza;
        SureBonusu = sureBonusu;
        HatasizBonusu = hatasizBonusu;
    }
}
