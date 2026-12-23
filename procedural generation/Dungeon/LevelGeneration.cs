using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;
using Pathfinding;
using TMPro;

public class LevelGeneration : MonoBehaviour
{
    Vector2 worldSize = new Vector2(4, 4);

    private GameObject[] Sproom;

    public Color default_room_color;

    public Color start_room_color;

    public Color item_room_color;

    public Color shop_room_color;

    public Color boss_room_color;

    public Color staff_room_color;

    public Color bar_room_color;

    public List<int> no_luck;

    public List<int> mandat_sp;

    public List<int> optional_sp;

    private Room[,] rooms;

    private GameObject[] gos;

    public List<GameObject> specialRooms;

    public GameObject button, elevator;

    List<Vector2> takenPositions = new List<Vector2>();

    int gridSizeX, gridSizeY;

    public int numberOfRooms;

    public GameObject roomWhiteObj;

    [Range(0,10)] public int GrowthSpeed, Offset, Base;

    void Awake()
    {
        int level = RunManager.Instance.currentFloor;
        numberOfRooms = Mathf.FloorToInt(GrowthSpeed * Mathf.Log(level + Offset) + Base); ;
        ;
        if (numberOfRooms >= (worldSize.x * 2) * (worldSize.y * 2))
        {
            numberOfRooms = Mathf.RoundToInt((worldSize.x * 2) * (worldSize.y * 2));
        }
        gridSizeX = Mathf.RoundToInt(worldSize.x);
        gridSizeY = Mathf.RoundToInt(worldSize.y);

        bool validMap = false;
        int tries = 0;
        while (!validMap)
        {
            CreateRoomsPrim();
            SetRoomDoors();
            int deadEndCount = CountDeadEnds();
            if (deadEndCount >= mandat_sp.Count)
            {
                validMap = true;
            }
            else
            {
                tries++;
                if(tries>10)
                {
                    Debug.Log("too many generation tries!!");
                    #if UNITY_EDITOR
                                UnityEditor.EditorApplication.isPlaying = false;
                    #else
                                Application.Quit();
                    #endif

                }
                ResetGeneration();
                
            }
        }
        SetRoomDoors();
        DrawMap();
    }


    void CreateRoomsPrim()
    {
        rooms = new Room[gridSizeX * 2, gridSizeY * 2];
        takenPositions.Clear();

        Vector2 center = Vector2.zero;
        int centerX = gridSizeX;
        int centerY = gridSizeY;

        rooms[centerX, centerY] = new Room(center, 1); // Start room
        takenPositions.Add(center);

        List<Vector2> frontier = GetNeighbors(center);

        int roomsCreated = 1;

        while (roomsCreated < numberOfRooms && frontier.Count > 0)
        {
            Vector2 pos = frontier[Random.Range(0, frontier.Count)];
            int x = (int)pos.x + gridSizeX;
            int y = (int)pos.y + gridSizeY;

            if (rooms[x, y] == null && NumberOfNeighbors(pos, takenPositions) == 1)
            {
                rooms[x, y] = new Room(pos, 0);
                takenPositions.Add(pos);
                roomsCreated++;

                foreach (var neighbor in GetNeighbors(pos))
                {
                    if (!takenPositions.Contains(neighbor) && !frontier.Contains(neighbor))
                        frontier.Add(neighbor);
                }
            }

            frontier.Remove(pos);
        }
    }

    List<Vector2> GetNeighbors(Vector2 pos)
    {
        List<Vector2> neighbors = new List<Vector2>();

        Vector2[] directions = { Vector2.up, Vector2.down, Vector2.left, Vector2.right };

        foreach (var dir in directions)
        {
            Vector2 newPos = pos + dir;
            if (Mathf.Abs(newPos.x) < gridSizeX && Mathf.Abs(newPos.y) < gridSizeY)
            {
                neighbors.Add(newPos);
            }
        }

        return neighbors;
    }

    int CountDeadEnds()
    {
        int deadEndCount = 0;
        foreach (Room room in rooms)
        {
            if (room == null)
            {
                continue;
            }

            int doorCount = 0;
            if (room.doorTop) doorCount++;
            if (room.doorBot) doorCount++;
            if (room.doorLeft) doorCount++;
            if (room.doorRight) doorCount++;

            if (doorCount == 1 && room.type != 1)
            {
                deadEndCount++;
            }
        }
        return deadEndCount;
    }

    void ResetGeneration()
    {
        rooms = null;
        takenPositions.Clear();
    }

    

    int NumberOfNeighbors(Vector2 checkingPos, List<Vector2> usedPositions)
    {
        int ret = 0;
        if (usedPositions.Contains(checkingPos + Vector2.right))
        {
            ret++;
        }
        if (usedPositions.Contains(checkingPos + Vector2.left))
        {
            ret++;
        }
        if (usedPositions.Contains(checkingPos + Vector2.up))
        {
            ret++;
        }
        if (usedPositions.Contains(checkingPos + Vector2.down))
        {
            ret++;
        }
        return ret;
    }

    void SetRoomDoors()
    {
        for (int x = 0; x < ((gridSizeX * 2)); x++)
        {
            for (int y=0; y < ((gridSizeY * 2)); y++) {
                if (rooms[x,y] == null)
                {
                    continue;
                }
                Vector2 gridPosition = new Vector2(x,y);
                if (y - 1 < 0)
                {
                    rooms[x, y].doorBot = false;
                }else
                {
                    rooms[x,y].doorBot = (rooms[x,y-1] != null);
                }
                if (y + 1 >= gridSizeY * 2)
                {
                    rooms[x, y].doorTop = false;
                }
                else
                {
                    rooms[x, y].doorTop = (rooms[x, y + 1] != null);
                }
                if (x - 1 < 0)
                {
                    rooms[x, y].doorLeft = false;
                }
                else
                {
                    rooms[x, y].doorLeft = (rooms[x - 1, y] != null);
                }
                if (x + 1 >= gridSizeX * 2)
                {
                    rooms[x, y].doorRight = false;
                }
                else
                {
                    rooms[x, y].doorRight = (rooms[x + 1, y] != null);
                }
            }       
        }

    }

    void DrawMap()
    {
        foreach (Room room in rooms)
        {
            if (room == null)
            {
                continue;
            }
            Vector2 drawPos = room.gridPos;
            drawPos.x *= 17;
            drawPos.y *= 11f;
            MapSpriteSelector mapper = Object.Instantiate(roomWhiteObj, drawPos, Quaternion.identity).GetComponent<MapSpriteSelector>();
            mapper.tag = "temp";
            mapper.type = room.type;
            mapper.up = room.doorTop;
            mapper.down = room.doorBot;
            mapper.right = room.doorRight;
            mapper.left = room.doorLeft;
        }
        FinalizeGeneration();
    
    }
    void FinalizeGeneration()
    {
        roomWhiteObj.SetActive(false);
        gos = GameObject.FindGameObjectsWithTag("temp");
        foreach (GameObject go in gos)
        {
            Destroy(go,0.001f); //suppression des placeholder de la génération par l'algo de prim
        }

        //génération des salles spéciales et scan pour Astar
        StartCoroutine(WaitThenAssignSpecialRooms());
    }

    void SpecialRooms()
    {
        //toutes les salles
        Sproom = GameObject.FindGameObjectsWithTag("room");

        foreach (GameObject room in Sproom)
        {
            int count = 0;
            RoomInfo roomInfo = room.GetComponent<RoomInfo>();

            if (roomInfo.up) count++;
            if (roomInfo.down) count++;
            if (roomInfo.left) count++;
            if (roomInfo.right) count++;

            if (count == 1 && roomInfo.type == 0)
            {
                specialRooms.Add(room); //tout les culs de sac
            }
        }

        //affectation des salles spéciales nécessaires
        while (mandat_sp.Count > 0)
        {
            int typ_sp = mandat_sp[Random.Range(0,mandat_sp.Count)];
            GameObject rm_sp = specialRooms[Random.Range(0, specialRooms.Count)];
            rm_sp.GetComponent<RoomInfo>().type = typ_sp;
            mandat_sp.Remove(typ_sp);
            specialRooms.Remove(rm_sp);
        }

        //affectation des salles spéciales optionnelles
        while (specialRooms.Count > 0 && optional_sp.Count > 0)
        {
            int typ_sp = optional_sp[Random.Range(0, optional_sp.Count)];
            GameObject rm_sp = specialRooms[Random.Range(0, specialRooms.Count)];
            int luck = Random.Range(0, 2);
            if (luck==1)
            {
                rm_sp.GetComponent<RoomInfo>().type = typ_sp;
            }else
            {
                no_luck.Add(typ_sp);
            }
            optional_sp.Remove(typ_sp);
            specialRooms.Remove(rm_sp);
        }

        //on colore les salles spéciales
        Color[] colormap = new Color[] {item_room_color, shop_room_color, boss_room_color, staff_room_color, bar_room_color };
        string[] namemap = new string[] { "Gamble_room", "Shop", "Boss_room", "Staff_room", "Bar" };
        int index = 0;
        foreach (GameObject room in Sproom)
        {
            int rm_type = room.GetComponent<RoomInfo>().type;
            if (rm_type > 1)
            {
                room.GetComponent<SpriteRenderer>().color = colormap[rm_type - 2];
                room.name = namemap[rm_type - 2];

                if (namemap[rm_type - 2] == "Boss_room")
                {
                    GameObject theButton = Instantiate(button, room.transform.position, Quaternion.identity, room.transform);
                    GameObject theElevator = Instantiate(elevator, room.transform.position, Quaternion.identity, room.transform);
                    theButton.transform.SetParent(room.transform);
                    theElevator.transform.SetParent(room.transform);
                    theButton.transform.localPosition = new Vector2(5f, -3f);
                    theElevator.transform.localPosition = new Vector2(-5f, 3f);
                    theButton.name = "button";
                    theElevator.name = "elevator";
                }
            }

            if (rm_type == 1) 
            {
                room.GetComponent<SpriteRenderer>().color = start_room_color;
                room.name = "Start_room";
            }

            if (rm_type == 0)
            {
                room.GetComponent<SpriteRenderer>().color = default_room_color;
                room.name = $"Room_{index}";
                index++;
            }

        }
        LevelName();
    }

    void LevelName()
    {
        TextMeshProUGUI text = GameObject.Find("EtageName").GetComponent<TextMeshProUGUI>();
        text.text = "Étage " + RunManager.Instance.currentFloor;
    }

    IEnumerator WaitThenAssignSpecialRooms()
    {
    yield return null; // attendre une frame
    SpecialRooms();
    var graphToScan = AstarPath.active.data.gridGraph;
    AstarPath.active.Scan(graphToScan);
    }
}
