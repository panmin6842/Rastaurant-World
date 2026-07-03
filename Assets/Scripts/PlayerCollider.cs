using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCollider : MonoBehaviour
{
    public Transform point;

    [SerializeField]
    Transform player;

    [SerializeField]
    Rigidbody stick1;
    [SerializeField]
    Rigidbody stick2;
    [SerializeField]
    Rigidbody stick3;
    [SerializeField]
    Rigidbody stick4;

    [SerializeField]
    GameObject wings;
    [SerializeField]
    GameObject spiderweb;

    [SerializeField]
    GameObject main;
    [SerializeField]
    GameObject regame;
    [SerializeField]
    GameObject gameClear;
    [SerializeField]
    GameObject clearTime;
    [SerializeField]
    GameObject clearContinue;

    float speed;

    static public PlayerCollider instance;

    private void Awake()
    {
        instance = this;
    }

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.CompareTag("Ground"))
        {
            PlayerCtrl.instance.playerAni.SetTrigger("JumpLand");
            StartCoroutine(ReSetTrigger());
            PlayerCtrl.instance.jumpCount = 2;
        }

        if(collision.collider.name == "harzard" /*|| collision.collider.name == "Box004"*/
            /*|| collision.collider.name == "¿ìµ¿±¹¹°"*/) 
        {
            transform.position = point.transform.position;
            CameraCtrl.instance.CameraPoint();
        }

        if (collision.collider.name == "Á£°¡¶ô")
        {
            stick1.isKinematic = false;
        }
        if (collision.collider.name == "Á£°¡¶ô1")
        {
            stick2.isKinematic = false;
        }

        if (collision.collider.name == "Á£°¡¶ô2")
        {
            stick3.isKinematic = false;
        }
        if (collision.collider.name == "Á£°¡¶ô3")
        {
            stick4.isKinematic = false;
        }
        if(collision.collider.name == "ClearZone")
        {
            PlayerCtrl.instance.gameClear = true;

            Time.timeScale = 0;
            GameManager.instance.click = true;
            main.SetActive(true);
            regame.SetActive(true);
            gameClear.SetActive(true);
            clearTime.SetActive(true);
            clearContinue.SetActive(true);
            Cursor.visible = true;
        }
    }

    IEnumerator ReSetTrigger()
    {
        yield return new WaitForSeconds(0.5f);
        PlayerCtrl.instance.playerAni.ResetTrigger("JumpLand");
    }

    IEnumerator ReSetDelay()
    {
        yield return new WaitForSeconds(0.25f);
        PlayerCtrl.instance.jumpCount = 2;
    }

    private void OnCollisionStay(Collision collision)
    {
        //PlayerCtrl.instance.movSpeed = ÀÌ ¼öÄ¡¸¦ º¯°æf;
        if (collision.collider.name == "µ·°¡½º")
        {
            MoveChange(1f, 1f); //MoveChange(°È±â ¼Óµµ, ´Þ¸®±â ¼Óµµ);

            spiderweb.SetActive(true);
            spiderweb.transform.position = Camera.main.WorldToScreenPoint(transform.position + new Vector3(0, 3.5f, 0));
        }

        if (collision.collider.name == "¼Ò½º1")
        {
            MoveChange(13f, 25f);
        }

        if (collision.collider.name == "Å¸²¿¾ß³¢")
        {
            MoveChange(13f, 25f);
        }
        if (collision.collider.name == "¿ìµ¿")
        {
            MoveChange(20f, 32f);

            wings.SetActive(true);
            wings.transform.position = Camera.main.WorldToScreenPoint(transform.position + new Vector3(0, 3.5f, 0)); //ÇÃ·¹ÀÌ¾î À§¿¡ µû¶ó°¡±â
        }
        if (collision.collider.name == "¿ìµ¿2")
        {
            MoveChange(20f, 32f);
            wings.SetActive(true);
            wings.transform.position = Camera.main.WorldToScreenPoint(transform.position + new Vector3(0, 3.5f, 0));
        }
        if (collision.collider.name == "ÃÊ¹ä")
        {
            MoveChange(13f, 25f);
        }
        if (collision.collider.name == "»þºê»þºê")
        {
            MoveChange(23f, 35f);
            wings.SetActive(true);
            wings.transform.position = Camera.main.WorldToScreenPoint(transform.position + new Vector3(0, 3.5f, 0));
        }
    }

    void MoveChange(float walk, float run)
    {
        PlayerCtrl.instance.dashChange = true;
        if (PlayerCtrl.instance.dash == false)
            PlayerCtrl.instance.movSpeed = walk;
        if (PlayerCtrl.instance.dash == true)
            PlayerCtrl.instance.movSpeed = run;
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.collider.name == "¼Ò½º1" || collision.collider.name == "µ·°¡½º" || collision.collider.name == "Å¸²¿¾ß³¢"
            || collision.collider.name == "¿ìµ¿" || collision.collider.name == "¿ìµ¿2" || collision.collider.name == "ÃÊ¹ä"
            || collision.collider.name == "»þºê»þºê")
        {
            PlayerCtrl.instance.movSpeed = 10f;
            PlayerCtrl.instance.dashChange = false;

            spiderweb.SetActive(false);
            wings.SetActive(false);
        }
    }
}
