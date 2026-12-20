using UnityEngine;

[CreateAssetMenu(fileName = "TerminalData", menuName = "ScriptableObjects/TerminalData", order = 1)]
public class TerminalData : ScriptableObject
{
    public string HeaderText;
    [TextArea(3, 10)]
    public string BodyText;
}
