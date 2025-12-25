using UnityEngine;
using Firebase;
using Firebase.Firestore;
using Firebase.Extensions;
using System.Collections.Generic;

public class FirestoreTest : MonoBehaviour
{
    FirebaseFirestore db;

    void Start()
    {
        FirebaseApp.CheckAndFixDependenciesAsync().ContinueWithOnMainThread(task =>
        {
            if (task.Result == DependencyStatus.Available)
            {
                Debug.Log("🔥 Firebase Ready!");

                db = FirebaseFirestore.DefaultInstance;

                TestWrite();
                TestRead();
            }
            else
            {
                Debug.LogError("Firebase not available: " + task.Result);
            }
        });
    }

    void TestWrite()
    {
        Dictionary<string, object> data = new Dictionary<string, object>()
        {
            { "message", "Hello from Unity" },
            { "timestamp", Timestamp.GetCurrentTimestamp() }
        };

        db.Collection("UnityTest")
          .Document("TestDoc")
          .SetAsync(data)
          .ContinueWithOnMainThread(task =>
        {
            if (task.IsCompleted)
                Debug.Log("✅ Firestore Write OK");
            else
                Debug.LogError("❌ Firestore Write Failed: " + task.Exception);
        });
    }

    void TestRead()
    {
        db.Collection("UnityTest")
          .Document("TestDoc")
          .GetSnapshotAsync()
          .ContinueWithOnMainThread(task =>
        {
            if (task.IsCompleted)
            {
                DocumentSnapshot snap = task.Result;

                if (snap.Exists)
                {
                    Debug.Log("📘 Firestore Read OK: " + snap.ToDictionary()["message"]);
                }
                else
                {
                    Debug.Log("⚠ Document not found");
                }
            }
            else
            {
                Debug.LogError("❌ Firestore Read Failed: " + task.Exception);
            }
        });
    }
}
