using System.Collections;
using UnityEngine;

namespace GrayFields
{
    public class PlayerHealth : MonoBehaviour
    {
        public int health = 5;

        [SerializeField] private GameObject failScreen;
        [SerializeField, Min(0f)] private float failScreenTime = 2f;

        private bool isDead;
        private bool worldCompleted;

        public void TakeDamage()
        {
            if (isDead || worldCompleted)
                return;

            health = Mathf.Max(health - 1, 0);
            Debug.Log("Saad's Health: " + health);
            if (health == 0)
                StartCoroutine(Die());
        }

        public void FallDamage()
        {
            if (isDead || worldCompleted)
                return;

            health = Mathf.Max(health - 1, 0);
            Debug.Log("Saad fell! Health: " + health);
            if (health == 0)
                StartCoroutine(Die());
            else
                RespawnAtCheckpoint();
        }

        public void CompleteWorld()
        {
            worldCompleted = true;
            StopPlayer(GetComponent<PlayerController>(), GetComponent<Rigidbody2D>());
        }

        private IEnumerator Die()
        {
            isDead = true;
            PlayerController movement = GetComponent<PlayerController>();
            Rigidbody2D body = GetComponent<Rigidbody2D>();
            bool restoreMovement = movement != null && movement.enabled;
            bool restoreSimulation = body != null && body.simulated;
            StopPlayer(movement, body);

            if (failScreen != null)
            {
                failScreen.SetActive(true);
                yield return new WaitForSecondsRealtime(failScreenTime);
                failScreen.SetActive(false);
            }

            if (!worldCompleted)
            {
                RespawnAtCheckpoint();
                if (restoreSimulation)
                    body.simulated = true;
                if (restoreMovement)
                    movement.enabled = true;
                health = 5;
            }

            isDead = false;
        }

        private static void StopPlayer(PlayerController movement, Rigidbody2D body)
        {
            if (movement != null)
                movement.enabled = false;
            if (body != null)
            {
                body.linearVelocity = Vector2.zero;
                body.simulated = false;
            }
        }

        private void RespawnAtCheckpoint()
        {
            CheckpointManager manager = FindFirstObjectByType<CheckpointManager>();
            if (manager != null)
                manager.RespawnPlayer(gameObject);
            else
                Debug.LogWarning("CheckpointManager not found!");
        }
    }
}
