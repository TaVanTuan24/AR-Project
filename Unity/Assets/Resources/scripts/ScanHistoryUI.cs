using UnityEngine;
using TMPro;
using System;

public class ScanHistoryUI : MonoBehaviour
{
    public static ScanHistoryUI Instance;

    [Header("UI References")]
    public Transform content;
    public GameObject historyItemPrefab;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            Debug.Log("🔥 ScanHistoryUI Awake");
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    public void AddHistory(string objectName)
    {
        Debug.Log("📌 AddHistory called: " + objectName);

        if (content == null || historyItemPrefab == null)
        {
            Debug.LogError("❌ content hoặc historyItemPrefab bị NULL");
            return;
        }

        GameObject item = Instantiate(historyItemPrefab, content);

        TMP_Text txt = item.GetComponentInChildren<TMP_Text>();
        if (txt == null)
        {
            Debug.LogError("❌ Không tìm thấy TMP_Text trong prefab");
            return;
        }

        string time = DateTime.Now.ToString("HH:mm:ss");
        txt.text = $"[{time}] {objectName}";
    }
}
