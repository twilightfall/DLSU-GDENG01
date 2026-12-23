using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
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
    enum MapSize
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

    [Header("DEBUG")]
    [SerializeField] List<Vector2Int> RoomsLeadingToExit = new();

    public Dictionary<Vector2Int, TeleporterRoom> Rooms = new();

    Dictionary<Vector2Int, List<Vector2Int>> MapMatrix;
    Stack<Vector2Int> visitedRooms = new();
    bool hasPathToExit = false;
    bool hasPathBack = false;
    int generationCount = 0;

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
        do
        {
            GenerateMaze();
            generationCount++;
        }
        while (!hasPathToExit && !hasPathBack);
        PrintMap(MapMatrix);
        print(generationCount);
        print(hasPathToExit);
        print(hasPathBack);
    }

    void GenerateMaze()
    {
        MapMatrix = new();

        for (int y = 0; y < (int)Size; y++)
        {
            for (int x = 0; x < (int)Size; x++)
            {
                
                GameObject room = Instantiate(TeleporterRoomPrefab, new Vector3(x * 15, 0, y * 15), Quaternion.identity, TPSpawnPoint);
                room.name = $"{x+1}-{y+1}";

                TeleporterRoom roomData = room.TryGetComponent<TeleporterRoom>(out roomData) ? roomData : null;
                roomData.SetRoomCoordinates(new Vector2Int(x + 1, y + 1));
                roomData.SetTerminalActive(false);

                Rooms.Add(new Vector2Int(x + 1, y + 1), roomData);
                MapMatrix.Add(new(x+1, y+1), new());
            }
        }

        // SET START ROOM WARP TARGETS
        switch (Size)
        {
            case MapSize.small:
                StartRoomCoordinates = new Vector2Int(3, 3);
                foreach (int dir in System.Enum.GetValues(typeof(WarpDirection)))
                {
                    StartRoom.SetWarpTarget((WarpDirection)dir, Rooms[new Vector2Int(3, 3)], 0);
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
        int exitX, exitY;
        List<Vector2Int> startAdjacent = new()
        {
            new Vector2Int(StartRoomCoordinates.x - 1, StartRoomCoordinates.y),
            new Vector2Int(StartRoomCoordinates.x + 1, StartRoomCoordinates.y),
            new Vector2Int(StartRoomCoordinates.x, StartRoomCoordinates.y + 1),
            new Vector2Int(StartRoomCoordinates.x, StartRoomCoordinates.y - 1),
            StartRoomCoordinates
        };

        do
        {
            exitX = UnityEngine.Random.Range(1, (int)Size+1);
            exitY = UnityEngine.Random.Range(1, (int)Size+1);
            ExitRoomCoordinates = new Vector2Int(exitX, exitY);
        }
        while (startAdjacent.Contains(new Vector2Int(exitX, exitY)));

        TeleporterRoom exitRoom = Rooms[ExitRoomCoordinates];
        exitRoom.MarkAsExit();

        // SET PATHS
        foreach (var room in Rooms)
        {
            List<WarpDirection> directions = new() { WarpDirection.North, WarpDirection.South, WarpDirection.East, WarpDirection.West };

            _ = room.Value.TryGetComponent<TeleporterRoom>(out TeleporterRoom currentRoomData) ? currentRoomData : null;

            int pathLength = 1;

            if (room.Key == ExitRoomCoordinates)
            {
                continue;
            }
            else if (room.Key == StartRoomCoordinates && currentRoomData != null)
            {
                foreach (int dir in System.Enum.GetValues(typeof(WarpDirection)))
                {
                    switch ((WarpDirection)dir)
                    {
                        case WarpDirection.North:
                            currentRoomData.SetWarpTarget(WarpDirection.North, Rooms[new(StartRoomCoordinates.x, StartRoomCoordinates.y + 1)], pathLength);
                            break;
                        case WarpDirection.South:
                            currentRoomData.SetWarpTarget(WarpDirection.South, Rooms[new(StartRoomCoordinates.x, StartRoomCoordinates.y - 1)], pathLength);
                            break;
                        case WarpDirection.East:
                            currentRoomData.SetWarpTarget(WarpDirection.East, Rooms[new(StartRoomCoordinates.x + 1, StartRoomCoordinates.y)], pathLength);
                            break;
                        case WarpDirection.West:
                            currentRoomData.SetWarpTarget(WarpDirection.West, Rooms[new(StartRoomCoordinates.x - 1, StartRoomCoordinates.y)], pathLength);
                            break;
                    }
                }

                // ADD ROOM TO ADJACENCY LIST
                MapMatrix[StartRoomCoordinates] = new()
                {
                    new(StartRoomCoordinates.x, StartRoomCoordinates.y + 1),
                    new(StartRoomCoordinates.x, StartRoomCoordinates.y - 1),
                    new(StartRoomCoordinates.x + 1, StartRoomCoordinates.y),
                    new(StartRoomCoordinates.x - 1, StartRoomCoordinates.y)
                };
                
            }
            else
            {
                //print($"=================={currentRoomData.RoomCoordinates}=================");
                int numberOfExits = UnityEngine.Random.Range(2, 5);

                currentRoomData.ExitPaths = numberOfExits;
                //print($"{numberOfExits} EXITS");

                // assign to random exit
                for (int exitPath = 0; exitPath < numberOfExits; exitPath++)
                {
                    int warpDir =  directions.Count == 1 ? 0 : UnityEngine.Random.Range(0, directions.Count);

                    WarpDirection dir = directions[warpDir];
                    //print($"{dir} exit to be assigned, and to be removed");

                    directions.Remove(dir);

                    pathLength = UnityEngine.Random.Range(1, 3);
                    //print($"{pathLength} length for this exit");

                    int xCoor = 0, yCoor = 0;
                    TeleporterRoom targetRoom;

                    switch (dir)
                    {
                        case WarpDirection.North:
                            xCoor = currentRoomData.RoomCoordinates.x;
                            yCoor = (currentRoomData.RoomCoordinates.y + pathLength) > 5 
                                ? (currentRoomData.RoomCoordinates.y + pathLength) % 5
                                : (currentRoomData.RoomCoordinates.y + pathLength);

                            targetRoom = Rooms[new(xCoor, yCoor == 0 ? 5 : yCoor)];

                            currentRoomData.SetWarpTarget(WarpDirection.North, targetRoom, pathLength);

                            if (targetRoom.isExit) RoomsLeadingToExit.Add(currentRoomData.RoomCoordinates);
                            break;
                        case WarpDirection.South:
                            xCoor = currentRoomData.RoomCoordinates.x;
                            yCoor = (currentRoomData.RoomCoordinates.y - pathLength) == 0 ? 5
                                : (currentRoomData.RoomCoordinates.y - pathLength) == -1 ? 4
                                : (currentRoomData.RoomCoordinates.y - pathLength);

                            targetRoom = Rooms[new(xCoor, yCoor)];

                            currentRoomData.SetWarpTarget(WarpDirection.South, targetRoom, pathLength);

                            if (targetRoom.isExit) RoomsLeadingToExit.Add(currentRoomData.RoomCoordinates);
                            break;
                        case WarpDirection.East:
                            xCoor = (currentRoomData.RoomCoordinates.x + pathLength) > 5 
                                ? (currentRoomData.RoomCoordinates.x + pathLength) % 5
                                : (currentRoomData.RoomCoordinates.x + pathLength);
                            yCoor = currentRoomData.RoomCoordinates.y;

                            targetRoom = Rooms[new(xCoor, yCoor)];

                            currentRoomData.SetWarpTarget(WarpDirection.East, targetRoom, pathLength);

                            if (targetRoom.isExit) RoomsLeadingToExit.Add(currentRoomData.RoomCoordinates);
                            break;
                        case WarpDirection.West:
                            xCoor = (currentRoomData.RoomCoordinates.x - pathLength) == 0 ? 5
                                : (currentRoomData.RoomCoordinates.x - pathLength) == -1 ? 4
                                : (currentRoomData.RoomCoordinates.x - pathLength);
                            yCoor = currentRoomData.RoomCoordinates.y;

                            targetRoom = Rooms[new(xCoor, yCoor)];

                            currentRoomData.SetWarpTarget(WarpDirection.West, targetRoom, pathLength);

                            if (targetRoom.isExit) RoomsLeadingToExit.Add(currentRoomData.RoomCoordinates);
                            break;
                    }

                    MapMatrix[currentRoomData.RoomCoordinates].Add(new(xCoor, yCoor));
                }
            }

            RoomsLeadingToExit = RoomsLeadingToExit.Distinct().ToList();
        }

        SearchExitPath(StartRoomCoordinates);
    }

    void PrintMap(Dictionary<Vector2Int, List<Vector2Int>> map)
    {
        foreach (var node in map)
        {
            string n = node.Key.ToString();
            string a = string.Empty;

            foreach (var adj in node.Value)
            {
                a += (adj.ToString() + "-->"); 
            }

            Debug.Log($"{n} :: {a}");
        }
    }

    bool ValidateGraph()
    {
        SearchExitPath(StartRoomCoordinates);

        return false;
    }

    void SearchExitPath(Vector2Int currentRoomCoordinates)
    {
        visitedRooms.Push(currentRoomCoordinates);

        if (currentRoomCoordinates == ExitRoomCoordinates)
        {
            return;
        }

        foreach (var room in MapMatrix[currentRoomCoordinates])
        {
            if (room == StartRoomCoordinates)
            {
                hasPathBack = true;
            }

            if (room == ExitRoomCoordinates)
            {
                hasPathToExit = true;
            }

            if (!visitedRooms.Contains(room))
            {
                SearchExitPath(room);
            }
        }
    }
}
