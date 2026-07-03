using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField]
    GameObject resume;
    [SerializeField]
    GameObject restart;
    [SerializeField]
    GameObject main;
    [SerializeField]
    GameObject regame;

    [SerializeField]
    GameObject pause;

    [SerializeField]
    GameObject play;
    [SerializeField]
    GameObject exit;

    [SerializeField]
    GameObject[] Clear;
    [SerializeField]
    GameObject titleCanvas;
    [SerializeField]
    GameObject light;
    

    public bool click;

    [SerializeField]
    AudioSource audioSound; //버튼 사운드
    [SerializeField]
    AudioSource doorSound; //문 사운드
    [SerializeField]
    AudioSource backSound; //배경 사운드
    [SerializeField]
    AudioSource camSound; //카메라 움직임 사운드
    [SerializeField]
    Animator doorAni;

    static public GameManager instance;

    private void Awake()
    {
        instance = this;
    }

    // Start is called before the first frame update
    void Start()
    {
        click = false;
        Cursor.visible = false; //커서 안 보이게 하기
    }

    // Update is called once per frame
    void Update()
    {
        if (SceneManager.GetActiveScene().name == "MainScene")
        {
            if (Input.GetKeyDown(KeyCode.Escape) && !click)
            {
                Time.timeScale = 0; //게임 멈추기
                resume.SetActive(true);
                main.SetActive(true);
                restart.SetActive(true);
                pause.SetActive(true);
                Cursor.visible = true; //커서 보이게 하기

                click = true;
            }
            else if (Input.GetKeyDown(KeyCode.Escape) && click)
            {
                NoClick();

            }
        }

        if(SceneManager.GetActiveScene().name == "TitleScene")
        {
            Cursor.visible = true;
        }

    }

    public void ReSume()
    {
        audioSound.Play();
        NoClick();
    }

    public void ReStart()
    {
        audioSound.Play();

        StartCoroutine(MainScene());

        NoClick();
    }

    public void Main()
    {
        audioSound.Play();
        SceneManager.LoadScene("TitleScene");
    }

    public void Play()
    {
        audioSound.Play(); //버튼 사운드 재생
        titleCanvas.SetActive(false); //화면에 있던 ui나 다른 이미지들을 없앰
        StartCoroutine(DoorOpen()); //코루틴
        Time.timeScale = 1;
    }

    IEnumerator DoorOpen()
    {
        yield return new WaitForSeconds(0.7f);
        backSound.Stop();
        doorSound.Play();
        yield return new WaitForSeconds(0.3f);
        
        light.SetActive(true);
        doorAni.SetTrigger("IsOpen"); //문열림
        StartCoroutine(CamMove());
    }

    IEnumerator CamMove()
    {
        yield return new WaitForSeconds(1f);
        camSound.Play();

        yield return new WaitForSeconds(0.5f);
        GameObject.Find("DoorV6").GetComponent<TitleCam>().enabled = true; //카메라가 움직일 수 있는 스크립트 켜기

        StartCoroutine(MoveMainScene());
    }

    IEnumerator MoveMainScene()
    {
        yield return new WaitForSeconds(2f);
        SceneManager.LoadScene("MainScene");
    }

    public void Exit()
    {
        audioSound.Play();
        Application.Quit();
    }

    IEnumerator MainScene()
    {
        yield return new WaitForSeconds(0.1f);
        SceneManager.LoadScene("MainScene");
    }

    IEnumerator TitleScene()
    {
        yield return new WaitForSeconds(0.1f);
        SceneManager.LoadScene("TitleScene");
    }

    public void clearContinue()
    {
        for(int i = 0; i < Clear.Length; i++)
        {
            Clear[i].SetActive(false);
        }
        Time.timeScale = 1;
        Cursor.visible = false;
        click = false;
    }

    void NoClick()
    {
        Time.timeScale = 1; //게임 진행
        resume.SetActive(false);
        restart.SetActive(false);
        main.SetActive(false);
        regame.SetActive(false);
        pause.SetActive(false);
        Cursor.visible = false; //커서 안 보이게 하기

        click = false;
    }
}
