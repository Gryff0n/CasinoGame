using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MapInfo : MonoBehaviour
{
    // Start is called before the first frame update
    public bool isVisible, isDiscovered;
    public SpriteRenderer spriteRenderer;
    public Color invisible;
    public Color visible;
    public Color discovered;
    public Color highlight;
    public MiniMap minimap;
    public Sprite unknown;
    private Sprite baseSprite;

    void Start()
    {
        spriteRenderer = gameObject.GetComponent<SpriteRenderer>();
        baseSprite = spriteRenderer.sprite;
    }

    // Update is called once per frame
    void Update()
    {

        if (!isVisible && !isDiscovered)
        {
            spriteRenderer.color = invisible;
            foreach (Renderer r in GetComponentsInChildren<Renderer>()) r.enabled = false;
        }
        else
        {

            foreach (Renderer r in GetComponentsInChildren<Renderer>()) r.enabled = true;
            spriteRenderer.color = discovered;
            spriteRenderer.sprite = isVisible && isDiscovered ? baseSprite : unknown;
        }

        if (gameObject == GameObject.Find("Rooms").GetComponent<TimeFreeze>().actRoom.GetComponent<RoomInfo>().MapSprite)
        {
            spriteRenderer.color = highlight;
        }
    }

}
