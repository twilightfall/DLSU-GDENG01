using Assets._Scripts.Common;
using System;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteractionController : MonoBehaviour
{
    [Header("Camera and Target")]
    [SerializeField] Camera mainCamera;
    [SerializeField] GameObject currentlyLookingAt;

    IInteractable interactionInterface;

    private void Awake()
    {
        mainCamera = GameObject.FindGameObjectWithTag("MainCamera").GetComponent<Camera>();
    }

    private void Update()
    {
        Interact();
    }

    private void LateUpdate()
    {
        Look();
    }

    void Look()
    {
        Ray ray = Camera.main.ViewportPointToRay(new Vector3(.5f, .5f, 0));

        if (Physics.Raycast(ray, out RaycastHit hit, 2f, ~LayerMask.GetMask("Ignore Raycast", "UI")))
        {
            currentlyLookingAt = hit.transform.gameObject;
            interactionInterface = currentlyLookingAt.TryGetComponent<IInteractable>(out IInteractable interactable) ? interactable : null;

            if (interactionInterface != null && interactionInterface.CanInteract)
            {
                HUDController.instance.ShowInteractionText(interactionInterface.InteractionPrompt);
            }
        }
        else
        {
            currentlyLookingAt = null;
            interactionInterface = null;

            HUDController.instance.HideInteractionText();
        }
    }

    private void Interact()
    {
        if (InputManager.instance.isInteracting)
        {
            Debug.Log("Interacting with: " + (currentlyLookingAt != null ? currentlyLookingAt.name : "nothing"));

            if (currentlyLookingAt != null && interactionInterface != null && interactionInterface.CanInteract)
            {
                interactionInterface.Interact();
            }

            InputManager.instance.isInteracting = false;
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawRay(mainCamera.transform.position, mainCamera.transform.forward * 2f);
    }
}
