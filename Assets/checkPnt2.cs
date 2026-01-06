using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class checkpoint2 : MonoBehaviour
{
    // Start is called before the first frame update
    public checkPoint cp;
    public coinManager cm;
    public int requiredCoinsoforLevel2 = 10;
    public player player;
    public GameObject bg;

    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            if (cm.coinCount >= requiredCoinsoforLevel2)
            {
                checkPoint.respawnPoint = other.transform.position.x;
                checkPoint.checkpointCoins = cm.coinCount;

            }
            else
            {
                Vector3 newPosition = player.transform.position;
                newPosition.x = checkPoint.respawnPoint;
                //newPosition.x = LevelManager.Instance.respawnPoint;
                bg.SetActive(true);
                RespawnCoins(player.coins);
                player.transform.position = newPosition;
                cm.coinCount = checkPoint.checkpointCoins;
            }
        }

    }
    public void clickedOk()
    {
        bg.SetActive(false);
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
}
