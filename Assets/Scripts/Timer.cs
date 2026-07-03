using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Timer : MonoBehaviour
{
    [SerializeField]
    Text timerText;
    [SerializeField]
    Text clearText;

    int hour;
    int minute;
    int second;

    float time;

    // Start is called before the first frame update
    void Start()
    {
        hour = 0;
        minute = 0;
        second = 0;
    }

    // Update is called once per frame
    void Update()
    {
        if(PlayerCtrl.instance.gameClear == false)
        {
            time += Time.deltaTime;

            hour = (int)time / 3600;
            minute = (int)time / 60 % 60;
            second = (int)time % 60;

            timerText.text = hour.ToString("00") + " : " + minute.ToString("00") + " : " + second.ToString("00");
        }
        if(PlayerCtrl.instance.gameClear == true)
        {
            clearText.text = "clear time " + hour.ToString("00") + " : " + minute.ToString("00") + " : " + second.ToString("00");
        }
    }
}
