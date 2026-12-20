using Assets._Scripts.Common;
using TMPro;
using UnityEngine;

public class TerminalController : MonoBehaviour, IInteractable
{
    [SerializeField] TerminalData terminalData;

    [Header("Terminal UI References")]
    [SerializeField] GameObject MonitorScreen;
    [SerializeField] TMP_Text Header;
    [SerializeField] TMP_Text Body;

    [SerializeField] bool interactionEnabled = true;

    public string InteractionPrompt => "Press [E] to access terminal";

    public bool CanInteract => interactionEnabled;

    public void Interact()
    {
        if (!MonitorScreen.activeInHierarchy) 
            MonitorScreen.SetActive(true);
        else 
            MonitorScreen.SetActive(false);
    }

    private void Awake()
    {
        if (terminalData != null)
        {
            Header.text = terminalData.HeaderText;
            Body.text = terminalData.BodyText;
        }
        else
        {
            Header.text = "ERROR";
            Body.text = "Terminal Data Not Found";
            Debug.LogError("TerminalData is not assigned in the inspector.");
        }
    }
}
