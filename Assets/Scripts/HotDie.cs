using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HotDie : MonoBehaviour
{
    public float time;

    public bool hotCollider; //오브젝트에 닿았을 때 

    float i;

    [SerializeField]
    Renderer playerColor;

    // Start is called before the first frame update
    void Start()
    {
        time = 0;
        hotCollider = false;
        i = 400f;
    }

    // Update is called once per frame
    void Update()
    {
        //if (Input.GetKeyDown(KeyCode.R))
        //{
        //    transform.position = PlayerCollider.instance.point.transform.position;
        //}

        if(hotCollider == true) //오브젝트에 닿았을 경우
        {
            time += Time.deltaTime;

            playerColor.material.color = new Color(255f, i / 255f, i / 255f); //플레이어 색이 점점 빨강으로 변함
            i -= 0.8f;

            if (time >= 3)
            {
                hotCollider = false;
                time = 0;
                i = 400f;
                playerColor.material.color = Color.white; //3초가 지나면 색 다시 원래로 돌아감
                
                transform.position = PlayerCollider.instance.point.transform.position;
                CameraCtrl.instance.CameraPoint();
            }
        }
        else
        {
            time = 0;
            i = 400f;
            playerColor.material.color = Color.white;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.name == "샤브샤브" || collision.collider.name == "우동2" || collision.collider.name == "우동" || collision.collider.name == "우동국물"
            /*|| collision.collider.name == "고기"*/)
        {
            hotCollider = true;
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.collider.name == "샤브샤브" || collision.collider.name == "우동2" || collision.collider.name == "우동" || collision.collider.name == "우동국물"
            /*|| collision.collider.name == "고기"*/)
        {
            hotCollider = false;
        }
    }
}
