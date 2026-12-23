using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Doors : MonoBehaviour
{
    // References
 
    public Camera cam;
    private Transform camPos;
    
    //Rooms size Variables
    
    public float height;
    public float width;

    // Vectors

    public Vector3 destination;

    // Camera transition speed

    public float camSpeed;

    // Tp Cooldown

    private bool canTp = true;
    public float doorsCooldown;

    //MiniMap
    private GameObject mapCamera;
    private Vector3 mapCamTarget;
    public float mapCamSpeed;

    // 

    void Start()
    {

        camPos = cam.GetComponent<Transform>();
        destination = new Vector3(camPos.position.x, camPos.position.y, camPos.position.z);
        mapCamera = GameObject.Find("Map Camera");
        mapCamTarget = new Vector2(mapCamera.transform.position.x, mapCamera.transform.position.y);
    }

    void OnCollisionEnter2D(Collision2D other)
    {
        if (canTp)
        {
            if (other.gameObject.tag == "DoorUp")
            {
                destination = new Vector3(destination.x, destination.y + height, camPos.position.z);
                mapCamTarget = new Vector2(mapCamTarget.x, mapCamTarget.y + 2.3f);
                TeleportPlayer(false, 5f);

            }
            else if (other.gameObject.tag == "DoorDown")
            {
                destination = new Vector3(destination.x, destination.y - height, camPos.position.z);
                mapCamTarget = new Vector2(mapCamTarget.x, mapCamTarget.y - 2.3f);
                TeleportPlayer(false, -4f);

            }
            else if (other.gameObject.tag == "DoorLeft")
            {
                destination = new Vector3(destination.x - width, destination.y, camPos.position.z);
                mapCamTarget = new Vector2(mapCamTarget.x - 3.2f, mapCamTarget.y);
                TeleportPlayer(true, -5f);
            }
            else if (other.gameObject.tag == "DoorRight")
            {
                destination = new Vector3(destination.x + width, destination.y, camPos.position.z);
                mapCamTarget = new Vector2(mapCamTarget.x + 3.2f, mapCamTarget.y);
                TeleportPlayer(true, 5f);
            }
        }
        else
        {
            return;
        }
    }

    void Update()
    {
        camPos.position = Vector3.MoveTowards(camPos.position, destination, Time.deltaTime * camSpeed);
        mapCamera.transform.position = Vector2.MoveTowards(mapCamera.transform.position, mapCamTarget, Time.deltaTime * mapCamSpeed);
    }

    void TeleportPlayer(bool _x, float val)
    {
        Vector3 currentPosition = transform.position;
        if (_x)
        {
            currentPosition.x += val;
        }
        else
        {
            currentPosition.y += val;
        }
        transform.position = currentPosition;
        StartCoroutine(TpCooldown());
    }
    public IEnumerator TpCooldown()
    {
        canTp = false;
        yield return null;
        GameObject.Find("Map Camera").GetComponent<MiniMap>().UpdateMap();
        yield return new WaitForSeconds(doorsCooldown);
        canTp = true;
    }
}
