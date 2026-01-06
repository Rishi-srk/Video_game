using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class checkPoint : MonoBehaviour
{
    public static float respawnPoint = -6.45f;
    public static int checkpointCoins = 1;
    public coinManager cm;
    public int requiredCoinsoforLevel1 = 5;
    public int requiredCoinsoforLevel2 = 10;
    public int level = 1;

    public player player;
    public GameObject bg;


    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
    private void OnTriggerEnter2D(Collider2D other)
    {


        {
            if (level == 1 && cm.coinCount >= requiredCoinsoforLevel1)
            {
                respawnPoint = other.transform.position.x;
                checkpointCoins = cm.coinCount;

                //LevelManager.Instance.UpdateRespawnPoint(transform.position.x);
                level += 1;
                //Debug.Log("respawnpoint", respawnPoint);
                //Debug.Log("checkpoint", checkpointCoins);



            }
            else if (level == 2 && cm.coinCount >= requiredCoinsoforLevel2)
            {
                respawnPoint = other.transform.position.x;
                checkpointCoins = cm.coinCount;
                //LevelManager.Instance.UpdateRespawnPoint(transform.position.x);
                level += 1;
                // Debug.Log("respawnpoint", respawnPoint);
                //Debug.Log("checkpoint", checkpointCoins);
            }
            else
            {
                Vector3 newPosition = player.transform.position;
                newPosition.x = respawnPoint;
                //newPosition.x = LevelManager.Instance.respawnPoint;
                bg.SetActive(true);
                RespawnCoins(player.coins);
                player.transform.position = newPosition;
                cm.coinCount = checkpointCoins;
            }
        }
    }

    private void RespawnCoins(GameObject[] coins)
    {
        Debug.Log("Respawning Coins");
        foreach (GameObject coin in coins)
        {
            coin.SetActive(true);
            Debug.Log("Coin Respawned: " + coin.name);
        }
    }
    public void clickedOk()
    {
        bg.SetActive(false);
    }
}
