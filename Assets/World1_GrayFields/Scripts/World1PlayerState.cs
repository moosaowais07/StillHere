using UnityEngine;

namespace GrayFields
{
    [RequireComponent(typeof(WeightSystem))]
    public class World1PlayerState : MonoBehaviour
    {
        private WeightSystem weight;
        private bool worldCompleted;

        private void Awake()
        {
            weight = GetComponent<WeightSystem>();
        }

        public void TakeHit()
        {
            if (!worldCompleted)
                weight.AddHitWeight();
        }

        public void RespawnAfterFall()
        {
            if (worldCompleted)
                return;

            CheckpointManager manager = FindFirstObjectByType<CheckpointManager>();
            if (manager != null)
                manager.RespawnPlayer(gameObject);
            else
                Debug.LogWarning("CheckpointManager not found!");
        }

        public void CompleteWorld()
        {
            worldCompleted = true;
            PlayerController movement = GetComponent<PlayerController>();
            Rigidbody2D body = GetComponent<Rigidbody2D>();
            if (movement != null)
                movement.enabled = false;
            if (body != null)
            {
                body.linearVelocity = Vector2.zero;
                body.simulated = false;
            }
        }
    }
}
