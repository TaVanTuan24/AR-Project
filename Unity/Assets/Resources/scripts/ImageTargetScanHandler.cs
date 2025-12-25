using UnityEngine;
using Vuforia;
using System.Collections;

public class ImageTargetScanHandler : MonoBehaviour
{
    ObserverBehaviour observer;

    [Header("Debounce Settings")]
    public float stableScanTime = 0.8f; // target phải ổn định 0.8s
    Coroutine debounceCoroutine;

    bool isTracking = false;
    bool hasScanned = false;

    void Awake()
    {
        observer = GetComponent<ObserverBehaviour>();
    }

    void OnEnable()
    {
        if (observer != null)
            observer.OnTargetStatusChanged += OnTargetStatusChanged;
    }

    void OnDisable()
    {
        if (observer != null)
            observer.OnTargetStatusChanged -= OnTargetStatusChanged;
    }

    void OnTargetStatusChanged(ObserverBehaviour behaviour, TargetStatus status)
    {
        if (status.Status == Status.TRACKED ||
            status.Status == Status.EXTENDED_TRACKED)
        {
            if (isTracking) return;

            isTracking = true;

            // bắt đầu debounce
            debounceCoroutine = StartCoroutine(
                DebounceScan(behaviour.TargetName)
            );
        }
        else if (status.Status == Status.NO_POSE)
        {
            ResetScanState();
        }

    }

    IEnumerator DebounceScan(string targetName)
    {
        yield return new WaitForSeconds(stableScanTime);
        StartCoroutine(AddHistorySafe(targetName));

        IEnumerator AddHistorySafe(string targetName)
        {
            while (ScanHistoryUI.Instance == null)
                yield return null;

            ScanHistoryUI.Instance.AddHistory(targetName);
        }


        // Nếu trong lúc chờ mà mất tracking → hủy
        if (!isTracking || hasScanned)
            yield break;

        hasScanned = true;

        Debug.Log("📷 Debounced scan: " + targetName);

        ScanLogger.Instance?.LogScan(targetName);

        // Cache check
        if (AIResponseCache.Instance != null &&
            AIResponseCache.Instance.Has(targetName))
        {
            AIDescriptionUI.Instance.ShowLoading(targetName);
            yield return new WaitForSeconds(0.2f);
            AIDescriptionUI.Instance.ShowResult(
                AIResponseCache.Instance.Get(targetName)
            );
        }
        else
        {
            AIDescriptionUI.Instance.ShowLoading(targetName);

            GeminiAPI.Instance.ExplainObject(targetName, (result) =>
            {
                if (!isTracking) return;

                AIResponseCache.Instance?.Set(targetName, result);
                AIDescriptionUI.Instance.ShowResult(result);
            });
        }
    }

    void ResetScanState()
    {
        isTracking = false;
        hasScanned = false;

        if (debounceCoroutine != null)
        {
            StopCoroutine(debounceCoroutine);
            debounceCoroutine = null;
        }

        AIDescriptionUI.Instance?.HideUI();
    }
}
