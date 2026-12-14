using UnityEngine;

public class Bullet : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    public float speed = 40;
    void Update()
    {
        transform.Translate(Vector3.up * Time.deltaTime * speed);
    }
}
