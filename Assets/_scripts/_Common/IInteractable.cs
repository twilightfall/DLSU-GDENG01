using System.Collections;
using UnityEngine;

namespace Assets._Scripts.Common
{
    public interface IInteractable
    {
        string InteractionPrompt { get; }
        bool CanInteract { get; }

        public void Interact();
    }
}