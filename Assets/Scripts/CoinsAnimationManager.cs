using System.Collections.Generic;
using Ebac.Core.Singleton;
using UnityEngine;

public class CoinsAnimationManager : Singleton<CoinsAnimationManager>
{
    [Header("Coins")]
    public List<ItemCollactableCoin> coins = new List<ItemCollactableCoin>();

    public void RegisterCoin(bool registerInList = true)
    {
        if (!registerInList) return;
    }
    public void RegisterCoin(ItemCollactableCoin coin)
    {
        if (coin == null) return;
        if (!coins.Contains(coin))
            coins.Add(coin);
    }

    public void UnregisterCoin(ItemCollactableCoin coin)
    {
        if (coin == null) return;
        coins.Remove(coin);
    }

    public void StartCoinsAnimation()
    {
        coins.RemoveAll(c => c == null);

        foreach (var coin in coins)
        {

        }
    }
}