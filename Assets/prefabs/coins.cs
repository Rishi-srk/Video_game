
using UnityEngine;

public class coins : MonoBehaviour
{
    // Start is called before the first frame update
   
   [SerializeField] private int value;
    

    private coinManager coinManager;

    /*private void Start()
    {
        coinManager = coinManager.instance;
    }*/

    /*private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !hasTriggered)
        {
            hasTriggered = true;
            coinManager.ChangeCoins(value);
            Destroy(gameObject);

        }
    }*/
}
