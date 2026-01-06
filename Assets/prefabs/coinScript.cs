using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

public class coinScript : MonoBehaviour
{
    public GameObject coin;
    public float spawnRate = 2;
    private float timer = 0;
    public float heightOffset = 5;
    // Start is called before the first frame update
    void Start()
    {
        spawn();
    }

    // Update is called once per frame
    void Update()
    {
        if (timer < spawnRate)
        {
            timer += Time.deltaTime;
        }
        else
        {
            timer = 0;
            spawn();
        }
    }
    void spawn()
    {
        float lowPoint = transform.position.y - heightOffset;
        float highPoint = transform.position.y + heightOffset;
        Instantiate(coin, new Vector3(transform.position.x, Random.Range(lowPoint, highPoint), 0), transform.rotation);
    }
}
