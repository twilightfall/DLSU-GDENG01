using System;
using System.Collections.Generic;
using UnityEngine;

public enum WarpDirection
{
    North,
    South,
    East,
    West
}

public class TeleporterGameMode : MonoBehaviour
{
    public enum MapSize
    {
        small = 5,
        medium = 7,
        large = 9
    }

    public static TeleporterGameMode Instance;

    [SerializeField] TeleporterRoom StartRoom;
    [SerializeField] GameObject TeleporterRoomPrefab;
    [SerializeField] Transform TPSpawnPoint;

    [Header("Map Settings")]
    [SerializeField] MapSize Size;
    [SerializeField] Vector2Int StartRoomCoordinates;
    [SerializeField] Vector2Int ExitRoomCoordinates;
    

    public Dictionary<Vector2Int, GameObject> Rooms = new();

    Vector3[,] MapGraph;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GenerateMaze();
    }

    void GenerateMaze()
    {
        MapGraph = new Vector3[(int)Size, (int)Size];
            
        for (int x = 0; x < (int)Size; x++)
        {
            for (int y = 0; y < (int)Size; y++)
            {
                MapGraph[x, y] = new Vector3(y * 15, 0, x * 15);
                GameObject room = Instantiate(TeleporterRoomPrefab, MapGraph[x, y], Quaternion.identity, TPSpawnPoint);
                room.name = $"{x + 1}x{y + 1}";

                TeleporterRoom roomData = room.TryGetComponent<TeleporterRoom>(out roomData) ? roomData : null;
                roomData.SetRoomCoordinates(new Vector2Int(x+1, y+1));
                roomData.SetTerminalActive(false);

                Rooms.Add(new Vector2Int(x+1, y+1), room);
            }
        }

        // SET START ROOM WARP TARGETS
        switch (Size)
        {
            case MapSize.small:
                foreach (int dir in Enum.GetValues(typeof(WarpDirection)))
                {
                    StartRoom.SetWarpTarget((WarpDirection)dir, Rooms[new Vector2Int(3, 3)].GetComponent<TeleporterRoom>());
                }
                break;
            case MapSize.medium:
                //StartRoom.GetComponent<TeleporterRoom>().SetWarpTarget();
                break;
            case MapSize.large:
                //StartRoom.GetComponent<TeleporterRoom>().SetWarpTarget();
                break;
        }

        // SET EXIT ROOM
        System.Random rand = new();
        
        int exitX, exitY;

        do
        {
            exitX = rand.Next(1, (int)Size);
            exitY = rand.Next(1, (int)Size);
        }
        while (exitX == 3 && exitY == 3);

        ExitRoomCoordinates = new Vector2Int(exitX, exitY);

        TeleporterRoom exitRoom = Rooms[ExitRoomCoordinates].GetComponent<TeleporterRoom>();
        exitRoom.MarkAsExit();

    }
}
