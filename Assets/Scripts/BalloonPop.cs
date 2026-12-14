
using UnityEngine;

public class BalloonPop : MonoBehaviour
{
    public AudioClip popSound;

    [Range(0f, 1f)]
    public float volume = 1f;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Bullet"))
        {
            // Play the balloon popping sound
            AudioSource.PlayClipAtPoint(popSound, Camera.main.transform.position, volume);

            // Destroy the bullet
            Destroy(collision.gameObject);

            // Destroy the balloon
            Destroy(gameObject);
        }
    }
}
