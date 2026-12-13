using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

public sealed class World4Lives : MonoBehaviour
{
    [SerializeField] private PlayerHealth health;
    [SerializeField] private ShadowArena arena;
    [SerializeField] private World3Screens screens;
    [SerializeField] private float invincibleTime = 1f;

    private float invincibleUntil;
    private bool resetting;

    public void Begin()
    {
        health.currentOrbs = health.maxOrbs;
        invincibleUntil = 0f;
        resetting = false;
    }

    public void TakeHit()
    {
        if (resetting || Time.unscaledTime < invincibleUntil)
            return;

        AudioManager.Play("Hurt"); // only plays when the hit actually counts

        invincibleUntil = Time.unscaledTime + invincibleTime;
        health.currentOrbs = Mathf.Max(0, health.currentOrbs - 1);
        if (health.currentOrbs == 0)
            StartCoroutine(ShowNotYetAndRespawn());
    }

    private IEnumerator ShowNotYetAndRespawn()
    {
        resetting = true;
        screens.HazardHit();
        yield return new WaitForSecondsRealtime(2f);
        RestoreOrbitingLives();
        arena.RespawnAfterLifeLost();
        resetting = false;
    }

    private void RestoreOrbitingLives()
    {
        health.currentOrbs = health.maxOrbs;

        FieldInfo orbsField = typeof(OrbitHealth).GetField("orbs",
            BindingFlags.Instance | BindingFlags.NonPublic);
        FieldInfo anglesField = typeof(OrbitHealth).GetField("angles",
            BindingFlags.Instance | BindingFlags.NonPublic);
        if (orbsField == null || anglesField == null)
            return;

        var orbs = (List<Transform>)orbsField.GetValue(GetComponent<OrbitHealth>());
        var angles = (List<float>)anglesField.GetValue(GetComponent<OrbitHealth>());
        foreach (Transform orb in orbs)
            if (orb != null) Destroy(orb.gameObject);
        orbs.Clear();
        angles.Clear();

        OrbitHealth orbitHealth = GetComponent<OrbitHealth>();
        for (int i = 0; i < health.maxOrbs; i++)
        {
            orbs.Add(Instantiate(orbitHealth.orbPrefab).transform);
            angles.Add(i * 360f / health.maxOrbs);
        }
    }
}