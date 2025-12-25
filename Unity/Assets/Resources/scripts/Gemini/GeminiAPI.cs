using UnityEngine;
using UnityEngine.Networking;
using System.Collections;
using System.Text;

public class GeminiAPI : MonoBehaviour
{
    public static GeminiAPI Instance;

    [Header("Gemini API Key")]
    public string apiKey;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void ExplainObject(string objectName, System.Action<string> callback)
    {
        StartCoroutine(CallGemini(objectName, callback));
    }

    IEnumerator CallGemini(string objectName, System.Action<string> callback)
    {
        string url =
        "https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent?key="
        + apiKey;

        string prompt = $"Hãy giải thích ngắn gọn, dễ hiểu về vật thể sau trong 1 đoạn khoảng 30 từ: {objectName}";

        string json =
        @"{
            ""contents"": [
                {
                    ""parts"": [
                        { ""text"": """ + prompt + @""" }
                    ]
                }
            ]
        }";

        byte[] bodyRaw = Encoding.UTF8.GetBytes(json);

        UnityWebRequest request = new UnityWebRequest(url, "POST");
        request.uploadHandler = new UploadHandlerRaw(bodyRaw);
        request.downloadHandler = new DownloadHandlerBuffer();
        request.SetRequestHeader("Content-Type", "application/json");

        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError(
                $"❌ Gemini Error\n" +
                $"Code: {request.responseCode}\n" +
                $"Error: {request.error}\n" +
                $"Response: {request.downloadHandler.text}"
            );

            callback?.Invoke("Không thể tải mô tả.");
        }
        else
        {
            string response = request.downloadHandler.text;
            string text = ParseGeminiResponse(response);
            callback?.Invoke(text);
        }
    }

    string ParseGeminiResponse(string json)
    {
        // Cách parse đơn giản (đủ dùng cho demo)
        int index = json.IndexOf("\"text\":");
        if (index < 0) return "Không có dữ liệu.";

        int start = json.IndexOf("\"", index + 7) + 1;
        int end = json.IndexOf("\"", start);

        return json.Substring(start, end - start);
    }
}
