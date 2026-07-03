using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraCtrl : MonoBehaviour
{
    [SerializeField]
    GameObject player;

    Vector3 cameraPoint;
    Quaternion cameraRotation;

    Vector3 offset;

    static public CameraCtrl instance;

    private void Awake()
    {
        instance = this;
    }

    // Start is called before the first frame update
    void Start()
    {
        offset = transform.position - player.transform.position;
        cameraPoint = transform.position;
        cameraRotation = transform.rotation;
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = player.transform.position + offset;
    }

    public void CameraPoint()
    {
        transform.position = cameraPoint;
        transform.rotation = cameraRotation;
    }
}
