using System;
using System.Collections.Generic;
using UnityEngine;
using Unity.Services.Core;
using Unity.Services.Analytics;
#if UNITY_6000_2_OR_NEWER
using UnityEngine.UnityConsent;
#endif

// Starts Unity Analytics once, when the game starts, and keeps running across all scenes.
// Put ONE of these on an empty object called "AnalyticsManager" in the FIRST scene that loads.
// (It's safe to put one in every world scene for testing: extra copies delete themselves.)
//
// Other scripts send events with:  AnalyticsManager.Record(new SomeEvent { ... });
// Events sent before Analytics has finished starting are kept and sent once it's ready.
// If Analytics can't start (no internet, project not linked), the game still works normally.
public class AnalyticsManager : MonoBehaviour
{
    public static bool IsReady { get; private set; }
    static AnalyticsManager instance;

    // Events recorded while Analytics was still starting up.
    static readonly List<Unity.Services.Analytics.Event> waiting = new List<Unity.Services.Analytics.Event>();
    const int MaxWaiting = 200;

    async void Awake()
    {
        if (instance != null) { Destroy(gameObject); return; }
        instance = this;
        DontDestroyOnLoad(gameObject);

        try
        {
            await UnityServices.InitializeAsync();

            // Playtesters are told beforehand that the game records anonymous gameplay stats,
            // so we switch data collection on here.
#if UNITY_6000_2_OR_NEWER
            ConsentState consent = EndUserConsent.GetConsentState();
            consent.AnalyticsIntent = ConsentStatus.Granted;
            EndUserConsent.SetConsentState(consent);
#else
            AnalyticsService.Instance.StartDataCollection();
#endif
            IsReady = true;
            Debug.Log("Analytics: ready, collecting data.");

            // Send anything that was recorded while we were starting up.
            foreach (var e in waiting) Send(e);
            if (waiting.Count > 0) Debug.Log("Analytics: sent " + waiting.Count + " event(s) recorded during start-up.");
            waiting.Clear();
        }
        catch (Exception e)
        {
            Debug.LogWarning("Analytics: could not start (" + e.Message + "). The game will run without analytics.");
        }
    }

    // Sends one custom event. If Analytics is still starting, the event waits and is sent once it's ready.
    public static void Record(Unity.Services.Analytics.Event analyticsEvent)
    {
        if (!IsReady)
        {
            if (waiting.Count < MaxWaiting) waiting.Add(analyticsEvent);
            return;
        }
        Send(analyticsEvent);
    }

    // Uploads all recorded events right now, instead of waiting for the next 60-second upload.
    // Call this after important moments (for example finishing a world).
    public static void Flush()
    {
        if (!IsReady) return;
        try { AnalyticsService.Instance.Flush(); }
        catch (Exception e) { Debug.LogWarning("Analytics: flush failed (" + e.Message + ")."); }
    }

    static void Send(Unity.Services.Analytics.Event analyticsEvent)
    {
        try
        {
            AnalyticsService.Instance.RecordEvent(analyticsEvent);
            Debug.Log("Analytics: recorded " + analyticsEvent.GetType().Name);
        }
        catch (Exception e)
        {
            Debug.LogWarning("Analytics: could not record event (" + e.Message + ").");
        }
    }

    // Upload before the game is minimised or closed, so the last events aren't lost.
    void OnApplicationPause(bool paused) { if (paused) Flush(); }
    void OnApplicationQuit() { Flush(); }
}