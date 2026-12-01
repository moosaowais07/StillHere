
using UnityEngine;

public class RainDrop : MonoBehaviour
{
    public int damage = 1;

    void Start()
    {
        Destroy(gameObject, 5f);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            GrayFields.PlayerHealth playerHealth =
                other.GetComponent<GrayFields.PlayerHealth>();

            if (playerHealth != null)
            {
                playerHealth.TakeDamage();
            }

            Destroy(gameObject);
        }
    }
}
