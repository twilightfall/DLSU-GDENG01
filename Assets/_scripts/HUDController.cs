using System;
using UnityEngine;

public class HUDController : MonoBehaviour
{
    public static HUDController instance;

    [SerializeField] RectTransform InteractionTextBox;
    [SerializeField] TMPro.TMP_Text InteractionText; 

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void ShowInteractionText(string text)
    {
        InteractionTextBox.gameObject.SetActive(true);
        InteractionText.text = text;
    }

    public void HideInteractionText()
    {
        InteractionTextBox.gameObject.SetActive(false);
        InteractionText.text = string.Empty;
    }
}
