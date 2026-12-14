using UnityEngine;

public class Target : MonoBehaviour
{
    //How much score the Taregt gives
    public int score = 0;
    //How fast the Target will move
    public float moveSpeed = 0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        //move the Target left on the x-axis
        transform.position += Vector3.left * moveSpeed * Time.deltaTime;


    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Bullet")
        {





            Destroy(collision.gameObject);

        }
    }
}
