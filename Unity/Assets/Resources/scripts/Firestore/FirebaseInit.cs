using Firebase;
using Firebase.Extensions;
using UnityEngine;

public class FirebaseInit : MonoBehaviour
{
    void Start()
    {
        FirebaseApp.CheckAndFixDependenciesAsync().ContinueWithOnMainThread(task => {
            var status = task.Result;
            if (status == DependencyStatus.Available)
            {
                Debug.Log("Firebase ready!");
            }
            else
            {
                Debug.LogError("Could not resolve Firebase: " + status);
            }
        });
    }
}
