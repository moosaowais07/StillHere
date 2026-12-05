using UnityEngine;

public class FallBarrier : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && other.TryGetComponent(out GrayFields.World1PlayerState player))
            player.RespawnAfterFall();
    }
}
