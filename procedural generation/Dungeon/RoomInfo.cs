using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class RoomInfo : MonoBehaviour
{
    public int type;
    public bool up, right, down, left;
    public GameObject MapSprite;
    public GameObject[] neighbours;
    private GameObject[] AllRooms;
    public bool playerInside;

    private void Start()
    {
        neighbours = new GameObject[4];
        MapSpriteSelector selector = transform.parent.gameObject.GetComponent<MapSpriteSelector>();
        type = selector.type;
        up = selector.up;
        down = selector.down;
        left = selector.left;
        right = selector.right;
        transform.SetParent(GameObject.Find("Rooms").transform);
        gameObject.tag = "room";
        NeighbourCells();
    }

    private void NeighbourCells()
    {
        var posx = gameObject.transform.position.x;
        var posy = gameObject.transform.position.y;
        Vector3[] neigh = new Vector3[] { new Vector3(posx, posy + 11f, 0), new Vector3(posx + 17f, posy, 0), new Vector3(posx, posy - 11f, 0), new Vector3(posx - 17f, posy, 0) };
        AllRooms = GameObject.FindGameObjectsWithTag("room");
        for (int i = 0; i < neigh.Length; i++)
        {
            if (!new bool[] { up, right, down, left }[i])
            {
                neighbours[i] = null; 
                continue;
            }

            foreach (GameObject room in AllRooms)
            {
                if (room.transform.position == neigh[i])
                {
                    neighbours[i] = room;
                    break;
                }
            }
        }
    }

}

