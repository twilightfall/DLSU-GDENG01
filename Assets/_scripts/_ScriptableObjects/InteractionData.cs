using UnityEngine;

[CreateAssetMenu(fileName = "InteractionData", menuName = "ScriptableObjects/InteractionData", order = 1)]
public class InteractionData : ScriptableObject
{
    public string HUDCommand;
    public bool interactionEnabled = true;
}