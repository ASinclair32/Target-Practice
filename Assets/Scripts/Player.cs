using UnityEngine;

public class Player : MonoBehaviour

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
    public float horizontalInput;
    public float speed = 10.0f;
    public float xRange = 10;
    public GameObject BulletPrefab;
    public AudioClip shootSound;

    [Range(0f, 1f)]
    public float shootVolume = 0.5f;
    void Update()
    {
        if (Time.timeScale == 0f)
        {
            return;
        }
        // Keep the player in bounds
        if (transform.position.x < -xRange)
        {
            transform.position = new Vector3(-xRange, transform.position.y, transform.position.z);
        }
        if (transform.position.x > xRange)
        {
            transform.position = new Vector3(xRange, transform.position.y, transform.position.z);
        }
        if (Input.GetKeyDown(KeyCode.Space))
        {
            // Launch a projectile from the player
            Instantiate(BulletPrefab, transform.position, BulletPrefab.transform.rotation);
            AudioSource.PlayClipAtPoint(shootSound, Camera.main.transform.position, shootVolume);
        }

        horizontalInput = Input.GetAxis("Horizontal");
        transform.Translate(Vector3.right * horizontalInput * Time.deltaTime * speed);
    }
}

