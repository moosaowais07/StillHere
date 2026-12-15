using System;
using System.Collections.Generic;
using UnityEngine;
using Unity.Services.Core;
using Unity.Services.Analytics;
#if UNITY_6000_2_OR_NEWER
using UnityEngine.UnityConsent;
#endif








public class AnalyticsManager : MonoBehaviour
{
    public static bool IsReady { get; private set; }
    static AnalyticsManager instance;

    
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

            
            
#if UNITY_6000_2_OR_NEWER
            ConsentState consent = EndUserConsent.GetConsentState();
            consent.AnalyticsIntent = ConsentStatus.Granted;
            EndUserConsent.SetConsentState(consent);
#else
            AnalyticsService.Instance.StartDataCollection();
#endif
            IsReady = true;
            Debug.Log("Analytics: ready, collecting data.");

            
            foreach (var e in waiting) Send(e);
            if (waiting.Count > 0) Debug.Log("Analytics: sent " + waiting.Count + " event(s) recorded during start-up.");
            waiting.Clear();
        }
        catch (Exception e)
        {
            Debug.LogWarning("Analytics: could not start (" + e.Message + "). The game will run without analytics.");
        }
    }

    
    public static void Record(Unity.Services.Analytics.Event analyticsEvent)
    {
        if (!IsReady)
        {
            if (waiting.Count < MaxWaiting) waiting.Add(analyticsEvent);
            return;
        }
        Send(analyticsEvent);
    }

    
    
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

    
    void OnApplicationPause(bool paused) { if (paused) Flush(); }
    void OnApplicationQuit() { Flush(); }
}