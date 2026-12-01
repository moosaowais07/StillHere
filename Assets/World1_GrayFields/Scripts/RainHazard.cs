using UnityEngine;

public class RainHazard : MonoBehaviour
{
    [SerializeField] private GameObject raindropPrefab;
    [SerializeField] private Transform player;
    [SerializeField, Min(0f)] private float activationDistance = 16f;
    [SerializeField, Min(0f)] private float startDelay;
    [SerializeField, Min(0.1f)] private float burstInterval = 3f;

    private float countdown;
    private int dropsRemaining;

    private void Start()
    {
        countdown = startDelay;
    }

    private void Update()
    {
        if (player == null || raindropPrefab == null ||
            Mathf.Abs(player.position.x - transform.position.x) > activationDistance)
            return;

        countdown -= Time.deltaTime;
        if (countdown > 0f)
            return;

        if (dropsRemaining == 0)
            dropsRemaining = 3;

        float horizontalOffset = (2 - dropsRemaining) * 0.65f;
        Vector3 dropPosition = transform.position + new Vector3(horizontalOffset, -0.5f, 0f);
        Instantiate(raindropPrefab, dropPosition, Quaternion.identity);
        dropsRemaining--;
        countdown = dropsRemaining > 0 ? 0.18f : burstInterval;
    }
}
