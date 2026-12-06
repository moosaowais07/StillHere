using UnityEngine;

// An arrow that falls down and disappears when it hits the floor or Saad.
public class FallingArrow : MonoBehaviour
{
    public float lifeTime = 3f;

    void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.isTrigger) Destroy(gameObject);
    }
}