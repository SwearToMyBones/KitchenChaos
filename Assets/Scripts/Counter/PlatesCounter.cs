using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlatesCounter : BaseCounter
{
    public event EventHandler OnPlateSpawned;
    public event EventHandler OnPlateRemoved;

    [SerializeField] private KitchenObjectSO platekitchenObjectSO;

    private float spawnPlateTimer;
    private float spawnPlateTimerMax = 4f;
    private int plateSpawnedAmount;
    private int plateSpawnedAmountMax = 4;

    private void Update()
    {
        //逻辑修改，先判断盘子数量是否已经达到Max，不够再生成盘子

        if (KitchenGameManager.Instance.IsGamePlaying() && plateSpawnedAmount < plateSpawnedAmountMax)
        {
            spawnPlateTimer += Time.deltaTime;

            if (spawnPlateTimer > spawnPlateTimerMax)
            {
                spawnPlateTimer = 0f;

                plateSpawnedAmount++;

                OnPlateSpawned?.Invoke(this, EventArgs.Empty);

            }
        }
    }


    public override void Interact(Player player)
    {
        if (!player.HasKitchenObject())
        {
            //玩家手中没有盘子
            if(plateSpawnedAmount > 0)
            {
                //柜台上至少有一个盘子
                plateSpawnedAmount--;

                KitchenObject.SpawnKitchenObject(platekitchenObjectSO, player);

                OnPlateRemoved?.Invoke(this, EventArgs.Empty);
            }
        }
    }
}
