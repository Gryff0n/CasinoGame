using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class MapSpriteSelector : MonoBehaviour
{
    public bool up, down, left, right;

    private GameObject[] spU, spD, spR, spL, spUD, spRL,
                  spUR, spUL, spDR, spDL, spULD, spRUL,
                  spDRU, spLDR, spUDRL;

    public int type;

    public Color normalColor, enterColor;


    private void Start()
    {
        string path = "Prefab/Rooms/";
        string[] path_complement = new string[] { "U", "D", "R", "L", "UD", "RL", "UR", "UL", "DR", "DL", "ULD", "RUL", "DRU", "LDR", "URDL" };

        GameObject[][] allFields = new GameObject[15][];

        for (int i = 0; i < allFields.Length; i++)
        {
            GameObject[] loaded = Resources.LoadAll<GameObject>(path + path_complement[i]);
            allFields[i] = loaded;
        }

        spU = allFields[0];
        spD = allFields[1];
        spR = allFields[2];
        spL = allFields[3];
        spUD = allFields[4];
        spRL = allFields[5];
        spUR = allFields[6];
        spUL = allFields[7];
        spDR = allFields[8];
        spDL = allFields[9];
        spULD = allFields[10];
        spRUL = allFields[11];
        spDRU = allFields[12];
        spLDR = allFields[13];
        spUDRL = allFields[14];

        PickRoom();
    }

    void PickRoom()
    {
        (bool up, bool down, bool left, bool right) dir = (up, down, left, right);

        GameObject[] selectedArray = dir switch
        {
            (true, true, true, true) => spUDRL,
            (true, true, true, false) => spULD,
            (true, true, false, true) => spDRU,
            (true, true, false, false) => spUD,
            (true, false, true, true) => spRUL,
            (true, false, true, false) => spUL,
            (true, false, false, true) => spUR,
            (true, false, false, false) => spU,
            (false, true, true, true) => spLDR,
            (false, true, true, false) => spDL,
            (false, true, false, true) => spDR,
            (false, true, false, false) => spD,
            (false, false, true, true) => spRL,
            (false, false, true, false) => spL,
            (false, false, false, true) => spR,
            _ => null
        };

        if (selectedArray != null)
        {
            GameObject Obj = selectedArray[Random.Range(0, selectedArray.Length)];
            Instantiate(Obj, transform.position, Quaternion.identity, gameObject.transform);
        }
    }
}
