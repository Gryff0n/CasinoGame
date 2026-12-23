using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class MiniMap : MonoBehaviour
{

    public GameObject[] AllRooms;
    public GameObject[] Icons;
    public GameObject canvas;
    public GameObject actRoom;
    public GameObject actSprite;
    private bool initialized = false;


    // Start is called before the first frame update
    public void MinimapStart()
    {
        StartCoroutine(DelayedStart());
    }

    // Update is called once per frame
    public void UpdateMap()
    {
        if (!initialized) return;

        actRoom = GameObject.Find("Rooms").GetComponent<TimeFreeze>().actRoom;
        actSprite = actRoom.GetComponent<RoomInfo>().MapSprite;
        MapInfo actMapInfo = actSprite.GetComponent<MapInfo>();
        actMapInfo.isVisible = true;
        actMapInfo.isDiscovered = true;

        foreach (GameObject room in actRoom.GetComponent<RoomInfo>().neighbours)
        {
            if (room != null)
            {
                var mapInfo = room.GetComponent<RoomInfo>().MapSprite.GetComponent<MapInfo>();
                mapInfo.isVisible = true;
            }
        }

    }


    IEnumerator DelayedStart()
    {
        yield return null;
        canvas = GameObject.Find("MapCanvas");
        AllRooms = GameObject.FindGameObjectsWithTag("room");
        foreach (GameObject room in AllRooms)
        {
            float x = (room.transform.position.x) / 17f * 3.2f;
            float y = (room.transform.position.y) / 11f * 2.3f;
            GameObject mapSprite = Instantiate(room.GetComponent<RoomInfo>().MapSprite, canvas.transform);
            mapSprite.transform.localPosition = new Vector3(x, y, 0);
            room.GetComponent<RoomInfo>().MapSprite = mapSprite;
            if (room.GetComponent<RoomInfo>().type >=2)
            {
                Instantiate(Icons[(room.GetComponent<RoomInfo>().type - 2)], mapSprite.transform);
            }
        }
        actRoom = GameObject.Find("Rooms").GetComponent<TimeFreeze>().actRoom;
        actSprite = actRoom.GetComponent<RoomInfo>().MapSprite;
        actSprite.GetComponent<MapInfo>().isVisible = true;
        actSprite.GetComponent<MapInfo>().isDiscovered = true;
        foreach (GameObject room in actRoom.GetComponent<RoomInfo>().neighbours)
        {
            if(room != null)
            {
                GameObject neighbourSprite = room.GetComponent<RoomInfo>().MapSprite;
                neighbourSprite.GetComponent<MapInfo>().isVisible = true;
            }

        }
        initialized = true;
    }
}
