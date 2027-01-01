using System.Collections;
using Unity.Cinemachine;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public PlayerStats playerData;

    public float accSpeed;
    public float speed;
    public float boostMaxSpeed;
    public float rotateSpeed;
    public float strafeSpeed;

    public float h, v;

    public Rigidbody2D rb;

    [Header("Boost")]
    public float boostCap;
    public float boostTimer;
    public bool canBoost = true;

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

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        speed = playerData.BaseMoveSpeed;
        boostMaxSpeed = playerData.BoostSpeed;

        boostCap = playerData.BoostCap;
        boostTimer = boostCap;
    }

    void Update()
    {
        h = Input.GetAxis("Horizontal");
        v = Input.GetAxis("Vertical");
    }

    void FixedUpdate()
    {
        MovePlayer(v);
        RotatePlayer(h, v);
        StrafeLR(strafeSpeed);
    }

    public void MovePlayer(float v)
    {
        float targetLens = lensOrg;

        bool boosting = v != 0 &&
                        Input.GetKey(KeyCode.LeftShift) &&
                        canBoost;

        if (v != 0)
        {
            float currentSpeed = boosting ? boostMaxSpeed : speed;

            rb.MovePosition(
                rb.position +
                (Vector2)rb.transform.up * v * currentSpeed * Time.fixedDeltaTime
            );

            targetLens = boosting ? lensMax : lensNorm;
        }

        if (boosting)
        {
            boostTimer -= Time.fixedDeltaTime;

            boostFX.SetActive(true);
            thrustFX.SetActive(false);
            frontFX.SetActive(false);

            if (boostTimer <= 0)
            {
                boostTimer = 0;
                canBoost = false;

                StartCoroutine(BoostCoolDown());
            }
        }
        else
        {
            boostFX.SetActive(false);
        }

        if (!boosting && v > 0)
        {
            thrustFX.SetActive(true);
            frontFX.SetActive(false);
        }
        else if (!boosting && v < 0)
        {
            thrustFX.SetActive(false);
            frontFX.SetActive(true);
        }
        else if (v == 0)
        {
            thrustFX.SetActive(false);
            frontFX.SetActive(false);
        }

        cinCam.Lens.OrthographicSize = Mathf.MoveTowards(
            cinCam.Lens.OrthographicSize,
            targetLens,
            zoomSpeed * Time.fixedDeltaTime
        );
    }

    public IEnumerator BoostCoolDown()
    {
        yield return new WaitForSeconds(boostCap);

        boostTimer = boostCap;
        canBoost = true;
    }

    public void RotatePlayer(float h, float v)
    {
        if (h != 0)
        {
            if (v >= 0)
                rb.MoveRotation(rb.rotation - h * rotateSpeed * Time.fixedDeltaTime);

            else
                rb.MoveRotation(rb.rotation + h * rotateSpeed * Time.fixedDeltaTime);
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
            rb.MovePosition(
                rb.position - (Vector2)rb.transform.right * strafeVal * Time.fixedDeltaTime
            );
        }
        else if (Input.GetKey(KeyCode.E))
        {
            rb.MovePosition(
                rb.position + (Vector2)rb.transform.right * strafeVal * Time.fixedDeltaTime
            );
        }
    }
}