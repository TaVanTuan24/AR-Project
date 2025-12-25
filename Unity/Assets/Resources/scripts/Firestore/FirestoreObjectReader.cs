using UnityEngine;
using Firebase.Firestore;
using Firebase.Extensions;

public class FirestoreObjectReader : MonoBehaviour
{
    public static FirestoreObjectReader Instance;
    FirebaseFirestore db;

    void Awake()
    {
        if (Instance == null)
            Instance = this;

        db = FirebaseFirestore.DefaultInstance;
    }

    public void LoadObject(string targetName)
    {
        db.Collection("objects")
          .Document(targetName)
          .GetSnapshotAsync()
          .ContinueWithOnMainThread(task =>
          {
              if (!task.Result.Exists)
              {
                  Debug.LogWarning("❌ Không có dữ liệu cho: " + targetName);
                  return;
              }

              var data = task.Result.ToDictionary();

              string name = data["name"].ToString();
              string desc = data["description"].ToString();

              UIARPanel.Instance.Show(name, desc);
          });
    }
}
