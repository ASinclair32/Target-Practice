using UnityEngine;

public class Bullet : MonoBehaviour
{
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
    public float speed = 40;
    void Update()
    {
        transform.Translate(Vector3.up * Time.deltaTime * speed);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Target")
        {
            Debug.Log("I have hit a Target");

           

            
            Destroy(collision.gameObject);
            //This adds the score of the hit egg, to the score held in the gamemanager
            gameManager.score += collision.GetComponent<Target>().score;

        }
    }
}
