using UnityEngine;
using UnityEngine.UI;

public class UIARPanel : MonoBehaviour
{
    public static UIARPanel Instance;

    public Text nameText;
    public Text descText;

    void Awake()
    {
        Instance = this;
        gameObject.SetActive(false);
    }

    public void Show(string name, string desc)
    {
        nameText.text = name;
        descText.text = desc;
        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }
}
