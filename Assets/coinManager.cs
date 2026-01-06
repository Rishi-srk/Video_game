using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class coinManager : MonoBehaviour
{

    public int coinCount;
    public TextMeshProUGUI coinText;

    void Update()
    {
        coinText.text = coinCount.ToString();   
    }
    /*public static coinManager instance;
    
    private int coins;
    [SerializeField] private TMP_Text coinsDisplay;
    private void Awake()
    {
        instance = this;
    }

    private void OnGUI()
    {
        coinsDisplay.text = coins.ToString();

    }
    public void ChangeCoins(int amount)
    {
        coins += amount;
    }*/
}
