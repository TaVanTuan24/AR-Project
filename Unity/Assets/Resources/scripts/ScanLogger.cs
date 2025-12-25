using UnityEngine;
using Firebase.Firestore;
using Firebase.Extensions;
using System.Collections.Generic;

public class ScanLogger : MonoBehaviour
{
    public static ScanLogger Instance;
    FirebaseFirestore db;

    void Awake()
    {
        if (Instance == null)
            Instance = this;

        db = FirebaseFirestore.DefaultInstance;
    }

    public void LogScan(string targetName)
    {
        Dictionary<string, object> scanData = new Dictionary<string, object>()
        {
            { "targetName", targetName },
            { "scannedAt", Timestamp.GetCurrentTimestamp() }
        };

        db.Collection("scan_logs")
          .AddAsync(scanData)
          .ContinueWithOnMainThread(task =>
          {
              if (task.IsCompleted)
              {
                  Debug.Log("✅ Scan saved to Firestore");
              }
              else
              {
                  Debug.LogError("❌ Firestore write failed: " + task.Exception);
              }
          });
    }
}
