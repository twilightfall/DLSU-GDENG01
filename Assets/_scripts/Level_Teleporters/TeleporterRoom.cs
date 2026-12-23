using System;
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
    public Vector2Int RoomCoordinates;
    [SerializeField] GameObject Terminal;
    [SerializeField] Transform SpawnPoint;
    [SerializeField] public bool isExit = false;
    public int ExitPaths;
    public Vector2Int N_ExitPath = new(0, 0);
    public Vector2Int S_ExitPath = new(0, 0);
    public Vector2Int E_ExitPath = new(0, 0);
    public Vector2Int W_ExitPath = new(0, 0);

    [Header("DEBUG")]
    [SerializeField] TMP_Text RoomCoorText;
    [SerializeField] TMP_Text NExitText;
    [SerializeField] TMP_Text SExitText;
    [SerializeField] TMP_Text EExitText;
    [SerializeField] TMP_Text WExitText;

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
        RoomCoorText.SetText(RoomCoordinates.ToString());
    }

    /// <summary>
    /// Mark Room as maze exit
    /// </summary>
    public void MarkAsExit()
    {
        isExit = true;
        SetTerminalActive(true);

        N_Warp.gameObject.GetComponent<BoxCollider>().enabled = false;
        S_Warp.gameObject.GetComponent<BoxCollider>().enabled = false;
        E_Warp.gameObject.GetComponent<BoxCollider>().enabled = false;
        W_Warp.gameObject.GetComponent<BoxCollider>().enabled = false;

        N_Dist.text = "X";
        S_Dist.text = "X";
        E_Dist.text = "X";
        W_Dist.text = "X";
        
        N_Dist.color = Color.red;
        S_Dist.color = Color.red;
        E_Dist.color = Color.red;
        W_Dist.color = Color.red;

        // SET TERMINAL DATA AND EXIT LEVEL
        Terminal.GetComponentInChildren<TerminalController>();
    }

    public void SetWarpTarget(WarpDirection direction, TeleporterRoom target, int distance)
    {
        switch (direction)
        {
            case WarpDirection.North:
                N_Warp.SetTarget(target);
                N_Dist.SetText("{0}", distance);
                N_ExitPath = target.RoomCoordinates;
                NExitText.SetText(target.RoomCoordinates.ToString());
                break;
            case WarpDirection.South:
                S_Warp.SetTarget(target);
                S_Dist.SetText("{0}", distance);
                S_ExitPath = target.RoomCoordinates;
                SExitText.SetText(target.RoomCoordinates.ToString());
                break;
            case WarpDirection.East:
                E_Warp.SetTarget(target);
                E_Dist.SetText("{0}", distance);
                E_ExitPath = target.RoomCoordinates;
                EExitText.SetText(target.RoomCoordinates.ToString());
                break;
            case WarpDirection.West:
                W_Warp.SetTarget(target);
                W_Dist.SetText("{0}", distance);
                W_ExitPath = target.RoomCoordinates;
                WExitText.SetText(target.RoomCoordinates.ToString());
                break;
        }
    }

    public void SetTerminalActive(bool isActive)
    {
        Terminal.SetActive(isActive);
    }
}
