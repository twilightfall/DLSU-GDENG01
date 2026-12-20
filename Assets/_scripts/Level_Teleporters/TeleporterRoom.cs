using TMPro;
using UnityEngine;

public class TeleporterRoom : MonoBehaviour
{
    [Header("Warp Triggers")]
    [SerializeField] TeleporterTrigger N_Warp;
    [SerializeField] TeleporterTrigger S_Warp;
    [SerializeField] TeleporterTrigger E_Warp;
    [SerializeField] TeleporterTrigger W_Warp;

    [Header("Distance Textblocks")]
    [SerializeField] TMP_Text N_Dist;
    [SerializeField] TMP_Text S_Dist;
    [SerializeField] TMP_Text E_Dist;
    [SerializeField] TMP_Text W_Dist;


    [Header("Room Settings")]
    [SerializeField] Vector2Int RoomCoordinates;
    [SerializeField] GameObject Terminal;
    [SerializeField] bool isExit = false;
    [SerializeField] Transform SpawnPoint;

    /// <summary>
    /// Get Spawn Point transform
    /// </summary>
    /// <returns>Room player spawn point</returns>
    public Transform GetSpawnPoint()
    {
        return SpawnPoint;
    }

    /// <summary>
    /// Sets the room coordinates.
    /// </summary>
    /// <param name="coordinates">The coordinates of the room on the grid</param>
    public void SetRoomCoordinates(Vector2Int coordinates)
    {
        RoomCoordinates = coordinates;
    }

    /// <summary>
    /// Mark Room as maze exit
    /// </summary>
    public void MarkAsExit()
    {
        isExit = true;
        SetTerminalActive(true);

        // SET TERMINAL DATA AND EXIT LEVEL
        Terminal.GetComponentInChildren<TerminalController>();
    }

    public void SetWarpTarget(WarpDirection direction, TeleporterRoom target)
    {
        switch (direction)
        {
            case WarpDirection.North:
                N_Warp.SetTarget(target);
                break;
            case WarpDirection.South:
                S_Warp.SetTarget(target);
                break;
            case WarpDirection.East:
                E_Warp.SetTarget(target);
                break;
            case WarpDirection.West:
                W_Warp.SetTarget(target);
                break;
        }
    }

    public void SetTerminalActive(bool isActive)
    {
        Terminal.SetActive(isActive);
    }
}
