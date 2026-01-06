using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Unity.VisualScripting.Dependencies.NCalc;
using UnityEngine;

public class player : MonoBehaviour
{
    [SerializeField] private float moveForce = 10f;
    [SerializeField] private float jumpForce = 11f;
    private float movementX; 
    public   Rigidbody2D mybody;
    private SpriteRenderer sr;
    private Animator anim;
    public coinManager cm;
    public GameObject[] coins;
    private string WALK_ANIMATION = "walk";
    private bool isGrounded = true;
    private string GROUND_TAG = "ground";
    private int coin_count=0;
    private int prev_count=0;
    //public int ques_count=0;
    public QueScript que;
    //public bool trigger=false;

    private void Awake()
    {
        mybody = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();

        sr = GetComponent<SpriteRenderer>();

    }

    
    // Start is called before the first frame update
    void Start()
    {
        gameObject.SetActive(true);
    }

    // Update is called once per frame
    void Update()
    {
        playerMoveKeyboard();
        AnimatePlayer();
        playerJump();
        display_que();
    }


    void playerMoveKeyboard()
    {
        movementX = Input.GetAxisRaw("Horizontal");
     
        //Debug.Log(movementX"move x value is: " +movement)
        transform.position += new Vector3(movementX, 0f , 0f) * Time.deltaTime * moveForce;
    }

    void AnimatePlayer()
    {
        if (movementX>0)
        {
            anim.SetBool(WALK_ANIMATION, true);
            sr.flipX = false;
        }
        else if (movementX<0)
        {
            anim.SetBool(WALK_ANIMATION, true);
            sr.flipX = true;
        }
        else
        {
            anim.SetBool(WALK_ANIMATION, false);
        }
        
 
    }

    void playerJump()
    {
        if(Input.GetButtonDown("Jump") && isGrounded)
        {
            isGrounded = false;
            mybody.AddForce(new Vector2(0f, jumpForce), ForceMode2D.Impulse);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag(GROUND_TAG))
        {
            isGrounded = true;
        }
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("coin"))
        {
            other.gameObject.SetActive(false);
            AddCoinToArray(other.gameObject);
            cm.coinCount += 1; //5+1
            coin_count += 1;   //5
            prev_count = coin_count;
        }
    }
    
     public void display_que()
    {
        if (prev_count % 5 == 0 && prev_count > 0)
        {
            //trigger = true;
            que.Setup((prev_count/5)-1);
            prev_count++;
        }
    }


    private void AddCoinToArray(GameObject coin)
    {
        // If coins array is null, initialize it with size 1 and add the coin
        if (coins == null)
        {
            coins = new GameObject[] { coin };
        }
        // If coins array is not null, add the coin to the end of the array
        else
        {
            // Create a new array with size one greater than the current coins array
            GameObject[] newCoinsArray = new GameObject[coins.Length + 1];

            // Copy existing coins to the new array
            for (int i = 0; i < coins.Length; i++)
            {
                newCoinsArray[i] = coins[i];
            }

            // Add the new coin to the end of the new array
            newCoinsArray[newCoinsArray.Length - 1] = coin;

            // Update the coins array reference to point to the new array
            coins = newCoinsArray;
        }
    }






    /*public Rigidbody2D myRigidbody;
    private float moveSpeed = 1;
    private float jumpSpeed = 2;

    public player play;*/
    /*void Start()
    {
        play = GameObject.FindGameObjectWithTag("player-1").GetComponent<player>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {

        }
    }*/
}
