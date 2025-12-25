using UnityEngine;
using TMPro;
using System.Collections;
using System;

public class AIDescriptionUI : MonoBehaviour
{
    public static AIDescriptionUI Instance;

    [Header("UI Root (ẩn/hiện)")]
    public GameObject uiRoot;

    [Header("Panels")]
    public GameObject loadingPanel;
    public GameObject resultPanel;

    [Header("Texts")]
    public TMP_Text loadingText;
    public TMP_Text descriptionText;

    [Header("Typing Effect")]
    public float typingSpeed = 0.03f;

    Coroutine typingCoroutine;
    string currentObjectName;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
        {
            Destroy(gameObject);
            return;
        }

        uiRoot.SetActive(false); // chỉ ẩn UI, không tắt Canvas
    }

    /* ================= UI FLOW ================= */

    public void ShowLoading(string objectName)
    {
        currentObjectName = objectName;

        uiRoot.SetActive(true);
        loadingPanel.SetActive(true);
        resultPanel.SetActive(false);

        loadingText.text = "AI đang phân tích...";
    }

    public void ShowResult(string text)
    {
        if (!uiRoot.activeSelf)
            return;

        loadingPanel.SetActive(false);
        resultPanel.SetActive(true);

        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);

        typingCoroutine = StartCoroutine(TypeText(text));
    }

    public void HideUI()
    {
        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);

        uiRoot.SetActive(false);
    }

    /* ================= SHOP ================= */

    public void OnBuyButtonClicked()
    {
        if (string.IsNullOrEmpty(currentObjectName))
            return;

        string encodedKeyword = Uri.EscapeDataString(currentObjectName);
        Application.OpenURL($"https://shopee.vn/search?keyword={encodedKeyword}");
    }

    IEnumerator TypeText(string text)
    {
        descriptionText.text = "";

        foreach (char c in text)
        {
            descriptionText.text += c;
            yield return new WaitForSeconds(typingSpeed);
        }
    }
}
