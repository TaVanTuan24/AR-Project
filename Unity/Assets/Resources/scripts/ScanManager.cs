using UnityEngine;

public class ScanManager : MonoBehaviour
{
    public static ScanManager Instance;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    public void OnImageDetected(string targetName)
    {
        Debug.Log("✅ ScanManager received target: " + targetName);

        AIDescriptionUI.Instance.ShowLoading(targetName);

        GeminiAPI.Instance.ExplainObject(targetName, (result) =>
        {
            Debug.Log("✅ AI result received");
            AIDescriptionUI.Instance.ShowResult(result);
        });
    }
}
