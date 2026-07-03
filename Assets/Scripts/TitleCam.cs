using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TitleCam : MonoBehaviour
{
    [SerializeField]
    Transform point;

    Camera cam;

    // Start is called before the first frame update
    void Start()
    {
        cam = Camera.main;
    }

    // Update is called once per frame
    void Update()
    {
        
        cam.transform.position = Vector3.MoveTowards(cam.transform.position, point.position, 0.1f);
    }
}
