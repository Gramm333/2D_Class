using System.Collections;
using UnityEngine;

public class PlayerAction : MonoBehaviour
{
    public Transform shootPos;

    public GameObject mainWeapon;
    public GameObject secondaryWeapon;
    public GameObject curWeapon;

    public float coolDownTimer;
    public float coolDownStart;
    public float coolDownSpeed;

    public bool canShoot;

    void Start()
    {
        canShoot = true;
        curWeapon = mainWeapon;
    }

    public void Update()
    {
        PlayerInput();
    }

    public void FixedUpdate()
    {

    }

    public void PlayerInput()
    {
        SwitchWeapon();
        ShootAtk();
    }

    public void SwitchWeapon()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            if (curWeapon == mainWeapon)
            {
                curWeapon = secondaryWeapon;
            }
            else if (curWeapon == secondaryWeapon)
            {
                curWeapon = mainWeapon;
            }

            Debug.Log("Current Weapon: " + curWeapon.name);
        }

    }

    public void ShootAtk()
    {
        if (Input.GetKeyDown(KeyCode.Space) && canShoot)
        {
            Instantiate(curWeapon, shootPos.position, transform.rotation);

            coolDownTimer = coolDownStart;
            canShoot = false;

            StartCoroutine(ShotCoolDown());
        }
    }

    public IEnumerator ShotCoolDown()
    {
        while (coolDownTimer > 0)
        {
            coolDownTimer -= coolDownSpeed * Time.deltaTime;
            yield return null;
        }

        coolDownTimer = 0;
        canShoot = true;
    }

}