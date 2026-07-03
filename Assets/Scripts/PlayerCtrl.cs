using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCtrl : MonoBehaviour
{
    Rigidbody rb;

    [SerializeField]
    Transform player; //플레이어 위치
    public BoxCollider playerCollider; //플레이어 콜라이더
    [SerializeField] 
    Transform cameraArm; //카메라 위치
    [SerializeField]
    Camera playerCamera; //카메라
    [SerializeField]
    AudioSource audioSource;
    public Animator playerAni; //플레이어 애니메이션
    public BoxCollider feetCollider;

    public float movSpeed; //움직이는 속도
    public float jumpPower; //점프 속도
    public float camSpeed; //카메라 속도
    public int jumpCount; //점프 횟수

    public bool dash; //달리기
    public bool dashChange;
    public bool gameClear;

    bool isMove; //움직였는지 아닌지

    static public PlayerCtrl instance;

    private void Awake()
    {
        instance = this;
    }

    // Start is called before the first frame update
    void Start()
    {
        rb = player.GetComponent<Rigidbody>();
        audioSource.Stop();

        movSpeed = 13f;
        jumpPower = 10.5f;
        jumpCount = 2;
        camSpeed = 5f;

        dash = false;
        dashChange = false;
        gameClear = false;
    }

    // Update is called once per frame
    void Update()
    {          
        Jump();

        if ((Input.GetMouseButton(0) && jumpCount == 2) || (Input.GetKey(KeyCode.LeftShift) && jumpCount == 2)) //달리기
        {
            dash = true;

            if(dashChange == false)
                movSpeed = 25f;
            playerAni.SetBool("isRun", true);
        }
        if (Input.GetMouseButtonUp(0) || (Input.GetMouseButtonUp(0) && !isMove) || 
            (Input.GetKeyUp(KeyCode.LeftShift) || (Input.GetKey(KeyCode.LeftShift) && !isMove)))
        {
            dash = false;

            movSpeed = 13f;
            playerAni.SetBool("isRun", false);
        }
    }

    private void FixedUpdate()
    {
        Move();
        LookAround();
    }

    void LookAround()
    {
        Vector2 mouseDelta = new Vector2(Input.GetAxis("Mouse X") * camSpeed, Input.GetAxis("Mouse Y") * camSpeed); //마우스 축 가져오기
        Vector3 cameraAngle = cameraArm.rotation.eulerAngles; //카메라 회전값 가져오기
        float x = cameraAngle.x - mouseDelta.y; //상하가 반대로 안 되기 위해서 -mouseDelta.y

        //상하 움직임 제한
        if (x < 180f)
            x = Mathf.Clamp(x, -20f, 30f);
        else
            x = Mathf.Clamp(x, 320f, 400f);

        cameraArm.rotation = Quaternion.Euler(x, cameraAngle.y + mouseDelta.x, cameraAngle.z);
    }

    private void Move()
    {
        Vector2 moveDalta = new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical")); //방향키 축 가져오기
        isMove = moveDalta.magnitude != 0; //움직이고 있는지 확인

        if (isMove)
        {
            Vector3 lookForward = new Vector3(cameraArm.forward.x, 0f, cameraArm.forward.z).normalized; //움직일 때의 플레이어 앞 정형화 해줌
            Vector3 lookRight = new Vector3(cameraArm.right.x, 0f, cameraArm.right.z).normalized;
            Vector3 moveDir = lookForward * moveDalta.y + lookRight * moveDalta.x;

            if (!CheckWall(moveDir)) //벽이나 오브젝트에 닿았을 경우 앞으로 나아가지 못하도록 함
            {
                transform.position += moveDir * Time.deltaTime * movSpeed;
            }
            player.forward = moveDir;   

            if(jumpCount == 2)
                playerAni.SetBool("isWalk", true);     
        }
        if (!isMove)
        {
            playerAni.SetBool("isWalk", false);
            playerAni.SetBool("isRun", false);
        }
        
        
    }

    bool CheckWall(Vector3 movedir)
    {
        movedir = transform.TransformDirection(movedir); //움직임 로컬 벡터를 월드 벡터로 전환
        
        float scope = 1f; //ray길이

        List<Vector3> rayPositions = new List<Vector3>();
        rayPositions.Add(player.position + Vector3.up * 0.3f); //발
        rayPositions.Add(player.position + Vector3.up * playerCollider.size.y); //가슴
        //rayPositions.Add(player.position + Vector3.right * playerCollider.size.y); //가슴
        rayPositions.Add(player.position + Vector3.up * playerCollider.size.y * 2); //머리

        foreach(Vector3 pos in rayPositions) //ray그리기
        {
            Debug.DrawRay(pos, -movedir * scope, Color.red);
        }

        foreach(Vector3 pos in rayPositions) //충돌
        {
            if(Physics.Raycast(pos, -movedir, out RaycastHit hit, scope))
            {
                if (hit.collider.name == "Collider" || hit.collider.name == "돈가스" || hit.collider.name == "초밥" || hit.collider.name == "타코야끼"|| hit.collider.name == "우동"
                    || hit.collider.name == "우동2" || hit.collider.name == "샤브샤브" || hit.collider.name == "그릇" || hit.collider.name == "초밥그릇")
                    return true;
            }
        }
        return false;
    }

    void Jump()
    {
        if (Input.GetKeyDown(KeyCode.Space) /*&& jumpCount <= 2 && jumpCount > 0*/)
        {
            if (jumpCount == 2)
                StartCoroutine(JumpStart()); //점프 딜레이

            if (jumpCount == 1)
            {
                rb.velocity = Vector3.zero; //일정한 값을 주기위해서 초기화
                rb.AddForce(Vector3.up * jumpPower, ForceMode.Impulse); //위로 힘을 줘서 점프하도록
                audioSource.Play();
                jumpCount--;
                playerAni.SetTrigger("DoubleJump");
            }
        }
    }

    IEnumerator JumpStart()
    {
        yield return new WaitForSeconds(0.1f);
        rb.velocity = Vector3.zero; //일정한 값을 주기위해서 초기화
        rb.AddForce(Vector3.up * jumpPower, ForceMode.Impulse); //위로 힘을 줘서 점프하도록
        audioSource.Play();
        jumpCount--;
        //playerAni.SetBool("isWalk", false);

        if(jumpCount == 1)
            playerAni.SetTrigger("isJump");
        
    }
}
