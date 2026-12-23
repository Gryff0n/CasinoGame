using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class elevator : MonoBehaviour
{

    private Animator anim;
    private GameObject button_boss;
    private bool isOpen;
    // Start is called before the first frame update
    void Start()
    {
        anim = gameObject.GetComponent<Animator>();
        button_boss = GameObject.Find("button");
    }

    // Update is called once per frame
    void Update()
    {
        if (button_boss.GetComponent<button>().isPressed)
        {
            anim.SetBool("boss_beaten", true);
            isOpen = true;
        }
    }

    void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.tag == "Player" && isOpen)
        {
            RunManager.Instance.AdvanceFloor();
            RunManager.Instance.GetComponent<SceneChanger>().ChangeScene();
        }
    }
}
