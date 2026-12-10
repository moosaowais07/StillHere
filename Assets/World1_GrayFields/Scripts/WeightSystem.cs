
using TMPro;
using UnityEngine;

public class WeightSystem : MonoBehaviour
{
    [Min(0.01f)] public float timeToReachMaximumWeight = 120f;
    public float weightIncreaseRate = 1f;
    [SerializeField, Min(0f)] private float weightPerHit = 15f;

    public float speedLossAtMaximumWeight = 3f;
    public float jumpLossAtMaximumWeight = 1f;
    [SerializeField, Range(1.5f, 10f)] private float jumpForceAtMaximumWeight = 1.5f;

    [SerializeField] private RectTransform meterFill;
    [SerializeField] private TMP_Text meterLabel;

    private float weight = 0f;
    private PlayerController player;
    private int displayedWeightPercent = -1;

    private float WeightProgress => Mathf.Clamp01(weight / Mathf.Max(0.01f, timeToReachMaximumWeight));
    public bool IsAtMaximumWeight => weight >= timeToReachMaximumWeight;

    void Start()
    {
        player = GetComponent<PlayerController>();
    }

    void Update()
    {
        if (player == null)
            return;

        weight += weightIncreaseRate * Time.deltaTime;
        weight = Mathf.Clamp(weight, 0f, timeToReachMaximumWeight);
        ApplyWeightToMovement();
    }

    private void ApplyWeightToMovement()
    {
        if (player == null)
            return;

        float progress = WeightProgress;

        player.moveSpeed = Mathf.Max(
            player.minimumMoveSpeed,
            5f - progress * speedLossAtMaximumWeight
        );

        player.jumpForce = Mathf.Lerp(
            10f,
            jumpForceAtMaximumWeight,
            progress
        );
    }

    private void LateUpdate()
    {
        float progress = WeightProgress;
        if (meterFill != null)
            meterFill.localScale = new Vector3(progress, 1f, 1f);

        int weightPercent = IsAtMaximumWeight ? 100 : Mathf.Min(99, Mathf.RoundToInt(progress * 100f));
        if (meterLabel != null && displayedWeightPercent != weightPercent)
        {
            meterLabel.SetText("Weight {0}%", weightPercent);
            displayedWeightPercent = weightPercent;
        }
    }

    public void CollectMemory()
    {
        weight = Mathf.Max(0f, weight - 30f);
    }

    public void ResetWeight()
    {
        weight = 0f;
        ApplyWeightToMovement();
    }

    public void AddHitWeight()
    {
        weight = Mathf.Clamp(weight + weightPerHit, 0f, timeToReachMaximumWeight);
    }
}
