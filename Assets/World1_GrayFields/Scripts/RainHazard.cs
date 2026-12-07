using UnityEngine;

public class RainHazard : MonoBehaviour
{
    [SerializeField] private GameObject raindropPrefab;
    [SerializeField] private Transform player;
    [SerializeField, Min(0f)] private float activationDistance = 16f;
    [SerializeField, Min(0f)] private float startDelay;
    [SerializeField, Min(0.1f)] private float burstInterval = 3f;
    [SerializeField] private GrayFields.World1PlayerState followPlayer;
    [SerializeField] private Vector2 followOffset = new Vector2(0.45f, 3.5f);
    [SerializeField, Min(0f)] private float followStartDistance = 4f;

    private float countdown;
    private int dropsRemaining;
    private Vector3 followVelocity;
    private float spawnX;
    private bool following;
    private SpriteRenderer cloudSprite;

    private void Start()
    {
        countdown = startDelay;
        if (followPlayer != null)
        {
            spawnX = followPlayer.transform.position.x;
            cloudSprite = GetComponent<SpriteRenderer>();
            if (cloudSprite != null)
                cloudSprite.enabled = false;
        }
    }

    private void Update()
    {
        if (followPlayer != null && !UpdateFollower())
            return;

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

    private Vector3 FollowPosition()
    {
        Vector3 position = followPlayer.transform.position + (Vector3)followOffset;
        position.z = transform.position.z;
        return position;
    }

    private bool UpdateFollower()
    {
        Vector3 target = FollowPosition();
        if (!following)
        {
            if (!followPlayer.IsPlaying || Mathf.Abs(followPlayer.transform.position.x - spawnX) < followStartDistance)
                return false;

            following = true;
            transform.position = target;
            if (cloudSprite != null)
                cloudSprite.enabled = true;
        }

        if ((target - transform.position).sqrMagnitude > 100f)
        {
            transform.position = target;
            followVelocity = Vector3.zero;
        }
        else
        {
            transform.position = Vector3.SmoothDamp(transform.position, target, ref followVelocity, 0.45f);
        }

        if (followPlayer.IsPlaying)
            return true;

        dropsRemaining = 0;
        countdown = startDelay;
        return false;
    }
}
