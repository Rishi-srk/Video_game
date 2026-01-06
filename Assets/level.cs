using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class level : MonoBehaviour
{
    // Start is called before the first frame update
    public static level Instance { get; private set; }

    public float respawnPoint = -6.45f;

    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    public void UpdateRespawnPoint(float newRespawnPoint)
    {
        respawnPoint = newRespawnPoint;
    }
}
