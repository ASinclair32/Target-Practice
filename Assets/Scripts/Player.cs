using UnityEngine;

public class Player : MonoBehaviour

{
    //This is the variable for how fast the basket moves
    public float moveSpeed = 5f;

    //Variable for holding the rigidbody
    private Rigidbody2D rb;

    //The gamemanger script
    private GameManager gameManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Referencing the rigidbody attached to the basket 
        rb = GetComponent<Rigidbody2D>();

        //gets the GameManager scriptfrom the first object in heiracrhcy with the gamecontroller tag
        gameManager = GameObject.FindGameObjectWithTag("GameManager").GetComponent<GameManager>();
    }

    // Update is called once per frame
    void Update()
    {
        float moveInput = 0f;

        if (Input.GetKey(KeyCode.A))
        {
            moveInput = -1f;
        }
        else if (Input.GetKey(KeyCode.D))
        {
            moveInput = 1f;
        }



        Vector2 newVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);



        rb.linearVelocity = newVelocity;
    }
}
