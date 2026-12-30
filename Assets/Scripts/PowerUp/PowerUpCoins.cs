using UnityEngine;

public class PowerUpCoins : PowerUpBase
{
    [Header("Coin Collector")]
    public float sizeAmount = 7;
    protected override void StartPowerUp() {

        base.StartPowerUp();
        PlayerController.Instance.ChangeCoinToCollectorSize(sizeAmount);
    }
    protected override void EndPowerUp() {

        base.EndPowerUp();
        PlayerController.Instance.ChangeCoinToCollectorSize(1);
    }

}
