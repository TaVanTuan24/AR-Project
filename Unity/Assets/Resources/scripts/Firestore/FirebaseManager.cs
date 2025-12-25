using UnityEngine;
using Firebase;
using Firebase.Firestore;
using System.Collections;

public class FirebaseManager : MonoBehaviour
{
    public static FirebaseManager Instance;

    public FirebaseFirestore DB { get; private set; }
    public bool IsReady { get; private set; } = false;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            StartCoroutine(InitFirebase());
        }
        else
        {
            Destroy(gameObject);
        }
    }

    IEnumerator InitFirebase()
    {
        var task = FirebaseApp.CheckAndFixDependenciesAsync();
        yield return new WaitUntil(() => task.IsCompleted);

        if (task.Result == DependencyStatus.Available)
        {
            DB = FirebaseFirestore.DefaultInstance;
            IsReady = true;
            Debug.Log("🔥 Firebase Ready");
        }
        else
        {
            Debug.LogError("❌ Firebase dependency error: " + task.Result);
        }
    }
}
