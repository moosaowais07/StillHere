using UnityEngine;

public class FallBarrier : MonoBehaviour{
    private void OnTriggerEnter2D(Collider2D other){
        if (other.CompareTag("Player"))
        {
            GrayFields.PlayerHealth playerHealth = other.GetComponent<GrayFields.PlayerHealth>();
            if (playerHealth != null)
                playerHealth.FallDamage();

        }
    }
}