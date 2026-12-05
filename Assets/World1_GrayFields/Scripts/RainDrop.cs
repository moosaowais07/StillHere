
using UnityEngine;

public class RainDrop : MonoBehaviour
{
    void Start()
    {
        Destroy(gameObject, 5f);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (other.TryGetComponent(out GrayFields.World1PlayerState player))
                player.TakeHit();

            Destroy(gameObject);
        }
    }
}
