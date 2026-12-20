using Assets._Scripts.Common;
using UnityEngine;

public class PortalAccess : MonoBehaviour, IInteractable
{
    [SerializeField] GameObject Portal;

    [SerializeField] bool interactionEnabled = true;

    public string InteractionPrompt => "Press [E] to activate portal";

    public bool CanInteract => interactionEnabled;

    public void Interact()
    {
        Portal.GetComponent<BoxCollider>().enabled = true;
    }
}
