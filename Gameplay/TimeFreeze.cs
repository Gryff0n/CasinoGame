using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TimeFreeze : MonoBehaviour
{

    public string[] roomNames;
    private Vector3[] roomCoords;
    private GameObject player;
    private GameObject[] AllRooms;
    private bool canUpdate = false;
    public SpriteRenderer spriterenderer;
    public GameObject actRoom;
    public GameObject mapCam;

    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(DelayedStart());   
    }

    // Update is called once per frame
    void Update()
    {
        if (canUpdate)
        {
            Vector3 playerPos = player.transform.position;
            Vector3 CloserRoom = roomCoords[0];
            string CloserRoom_name = roomNames[0];
            int n = roomCoords.Length;
            for (int i = 1; i < n; i++)
            {
                if (Vector3.Distance(CloserRoom, playerPos) > Vector3.Distance(roomCoords[i], playerPos))
                {
                    CloserRoom = roomCoords[i];
                    CloserRoom_name = roomNames[i];
                }
            }
            foreach (GameObject room in AllRooms)
            {
                if (room.name != CloserRoom_name) room.GetComponent<RoomInfo>().playerInside = false;
                else 
                {
                    room.GetComponent<RoomInfo>().playerInside = true;
                    actRoom = room;
                } 
                spriterenderer = room.GetComponent<SpriteRenderer>();
                float r = spriterenderer.color.r;
                float g = spriterenderer.color.g;
                float b = spriterenderer.color.b;
                if (room.GetComponent<RoomInfo>().playerInside) spriterenderer.color = new Color(r, g, b, 0f);
                //else spriterenderer.color = new Color(r, g, b, 0.3f);
            }
        }
        
    }

    IEnumerator DelayedStart()
    {
        yield return null;
        AllRooms = GameObject.FindGameObjectsWithTag("room");
        int n = AllRooms.Length;
        roomNames = new string[n];
        roomCoords = new Vector3[n];
        for (int i = 0; i < n; i++)
        {
            GameObject room = AllRooms[i];
            roomNames[i] = room.name;
            roomCoords[i] = room.transform.position;
        }
        player = GameObject.FindGameObjectWithTag("Player");
        canUpdate = true;
        mapCam.GetComponent<MiniMap>().MinimapStart();
    }
}
