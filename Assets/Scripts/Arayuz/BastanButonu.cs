using System;
using UnityEngine;
using UnityEngine.UI;

public static class BastanButonu
{
    public static Button Kur(Transform ust, Vector2 konum, Action basildi)
    {
        return IkonButonu.Kur("BastanButonu", ust, konum, YenidenIkonu.Al(), basildi);
    }
}
