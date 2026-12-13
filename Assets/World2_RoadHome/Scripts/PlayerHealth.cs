using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    public int maxOrbs = 3;
    public int currentOrbs;
    public float invincibleTime = 1f;
    public float failScreenTime = 2f;
    public GameObject failScreen;
    public GameObject releasedOrbPrefab;
    public static Vector3 checkpointPosition;
    public static bool hasCheckpoint;
    float invincibleUntil;

    Vector3 startPosition;
    public float fallLimit = -12f;
    bool dead;
    Rigidbody2D rb;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    public static void ResetCheckpoint()
    {
        hasCheckpoint = false;
        checkpointPosition = Vector3.zero;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created

    void Start()
    {
        currentOrbs = maxOrbs;
        rb = GetComponent<Rigidbody2D>();
        startPosition = transform.position;

        if (hasCheckpoint) transform.position = checkpointPosition;
    }

    public void FallRespawn()
    {
        Rigidbody2D body = GetComponent<Rigidbody2D>();
        if (body != null) body.linearVelocity = Vector2.zero;

        if (hasCheckpoint)
            transform.position = checkpointPosition;
        else
            transform.position = startPosition;
    }

    void Update()
    {
        if (transform.position.y < fallLimit)
        {
            FallRespawn();
        }
    }

    public void TakeHit()
    {
        if (dead || Time.time < invincibleUntil) return;

        AudioManager.Play("Hurt"); // only plays when the hit actually counts

        currentOrbs--;
        invincibleUntil = Time.time + invincibleTime;

        if (releasedOrbPrefab != null)
        {
            Instantiate(releasedOrbPrefab, transform.position, Quaternion.identity);
        }

        if (currentOrbs <= 0)
        {
            StartCoroutine(Die());
        }
    }

    IEnumerator Die()
    {
        dead = true;

        PlayerMovement move = GetComponent<PlayerMovement>();
        Breathe breathe = GetComponent<Breathe>();
        if (move != null) move.enabled = false;
        if (breathe != null) breathe.enabled = false;
        rb.linearVelocity = Vector2.zero;

        if (failScreen != null) failScreen.SetActive(true);
        yield return new WaitForSecondsRealtime(failScreenTime);

        SceneManager.LoadScene(gameObject.scene.buildIndex);
    }
}
