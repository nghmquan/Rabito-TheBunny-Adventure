using System.Collections.Generic;
using UnityEngine;

public class Coin : Item
{
    private static readonly List<Coin> activeCoins = new List<Coin>();
    public static IReadOnlyList<Coin> ActiveCoins => activeCoins;

    private void OnEnable()
    {
        if (!activeCoins.Contains(this))
        {
            activeCoins.Add(this);
        }
    }

    private void OnDisable()
    {
        activeCoins.Remove(this);
    }
}
