using Unity.Cinemachine;
using Unity.Mathematics;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{

    public float accSpeed;
    public float speed;
    public float boostMaxSpeed;
    public float rotateSpeed;
    public float strafeSpeed;
    public float h, v;
    public Rigidbody2D rb;

    [Header("Player side rotation")]
    public float orgRotPos;
    public float maxRotPosL;
    public float maxRotPosR;
    public float rotSpeedY;

    [Header("Thrusters")]
    public GameObject boostFX;
    public GameObject thrustFX;
    public GameObject leftStrafeFX;
    public GameObject rightStrafeFX;
    public GameObject frontFX;

    [Header("Camera Components")]
    public CinemachineCamera cinCam;
    public float lensMax;
    public float lensNorm;
    public float lensOrg;
    public float zoomSpeed;

    static void SetLog(string msg)
    {
        Debug.Log(msg);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        h = Input.GetAxis("Horizontal");
        v = Input.GetAxis("Vertical");
    }
    void FixedUpdate()
    {
        MovePlayer(v);
        RotatePlayer(h, v);
        //RotateYAxis(h);
        StrafeLR(strafeSpeed);
    }

    public void MovePlayer(float v)
    {
        float targetLens = lensOrg;

        if (v != 0)
        {
            rb.MovePosition(rb.position + (Vector2)rb.transform.up * v * speed * Time.fixedDeltaTime);
            targetLens = lensNorm;
        }

        if (v != 0 && Input.GetKey(KeyCode.LeftShift))
        {
            rb.MovePosition(rb.position + (Vector2)rb.transform.up * v * boostMaxSpeed * Time.fixedDeltaTime);
            targetLens = lensMax;

            boostFX.SetActive(true);
            thrustFX.SetActive(false);
            frontFX.SetActive(false);
        }

        if (v > 0)
        {
            thrustFX.SetActive(true);
            frontFX.SetActive(false);
        }
        else if (v < 0)
        {
            thrustFX.SetActive(false);
            frontFX.SetActive(true);
        }
        else
        {
            thrustFX.SetActive(false);
            frontFX.SetActive(false);
            boostFX.SetActive(false);
        }

        cinCam.Lens.OrthographicSize = Mathf.MoveTowards(
            cinCam.Lens.OrthographicSize,
            targetLens,
            zoomSpeed * Time.fixedDeltaTime
        );
    }
    public void RotatePlayer(float h,float v)
    {
        if (h != 0)
        {
            if (v >= 0)
            {
                rb.MoveRotation(rb.rotation - h * rotateSpeed * Time.fixedDeltaTime);
            }
            else if (v < 0)
            {
                rb.MoveRotation(rb.rotation + h * rotateSpeed * Time.fixedDeltaTime);
            }

        }
        if (h > 0)
        {
            rightStrafeFX.SetActive(false);
            leftStrafeFX.SetActive(true);
        }
        else if (h < 0)
        {
            rightStrafeFX.SetActive(true);
            leftStrafeFX.SetActive(false);
        }
        else
        {
            rightStrafeFX.SetActive(false);
            leftStrafeFX.SetActive(false);
        }
    }

    public void StrafeLR(float strafeVal)
    {
        if (Input.GetKey(KeyCode.Q))
        {
            rb.MovePosition(rb.position - (Vector2)rb.transform.right * strafeVal * Time.fixedDeltaTime);
        }
        else if (Input.GetKey(KeyCode.E))
        {
            rb.MovePosition(rb.position + (Vector2)rb.transform.right * strafeVal * Time.fixedDeltaTime);

        }
    }
    public void Booster(float v)
    {
        if (v != 0 && Input.GetKey(KeyCode.LeftShift))
        {
            rb.MovePosition(rb.position + (Vector2)rb.transform.up * v * boostMaxSpeed * Time.fixedDeltaTime);
        }
    }





    //public void RotateYAxis(float h)
    //{
    //    if (h > 0)
    //    {
    //        transform.localRotation = Quaternion.Euler(0,Mathf.MoveTowardsAngle
    //            (transform.localEulerAngles.y, maxRotPosR, rotSpeedY * Time.fixedDeltaTime),0);
    //    }
    //    else if (h < 0)
    //    {
    //        transform.localRotation = Quaternion.Euler(0,Mathf.MoveTowardsAngle
    //            (transform.localEulerAngles.y, maxRotPosL, rotSpeedY * Time.fixedDeltaTime),0);
    //    }
    //    else
    //    {
    //        transform.localRotation = Quaternion.Euler(0,Mathf.MoveTowardsAngle
    //            (transform.localEulerAngles.y, orgRotPos, rotSpeedY * Time.fixedDeltaTime),0);
    //    }
    //}

}
