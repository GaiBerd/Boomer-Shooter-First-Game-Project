using System.Collections;
using UnityEngine;

public class Shooting : MonoBehaviour
{
    [Header("Ammo Settings")]
    public int clipSize = 4;        // Max in launcher
    public int currentClip;         // Currently in launcher
    public int reserveAmmo = 20;    // Total extra ammo

    [Header("Weapon Stats")]
    public float rocketSpeed = 40f;
    public float fireRate = 0.5f;
    public float reloadTime = 2.0f;

    [Header("References")]
    public GameObject rocket;
    public GameObject rocketspawn;

    private bool isFiringCooldown = false;
    private bool isReloading = false;

    void Start()
    {
        currentClip = clipSize; // Start with a full launcher
    }

    // 1. In Update(), change the reload start to this:
    void Update()
    {
        // Start reloading if R is pressed OR if we are empty and have reserves
        bool wantsToReload = Input.GetKeyDown(KeyCode.R) || (currentClip <= 0 && !isReloading);

        if (wantsToReload && currentClip < clipSize && reserveAmmo > 0 && !isReloading)
        {
            StartCoroutine(ReloadOneByOne());
        }

        // INTERRUPT: If we press Fire while reloading, stop the reload to shoot
        if (Input.GetMouseButtonDown(0) && isReloading && currentClip > 0)
        {
            isReloading = false; // This will break the loop in the Coroutine
        }

        // Normal shooting logic
        if (Input.GetMouseButton(0) && currentClip > 0 && !isFiringCooldown && !isReloading)
        {
            Fire();
        }
    }

    // 2. The new looping Coroutine
    IEnumerator ReloadOneByOne()
    {
        isReloading = true;

        // Initial delay before the first rocket goes in (optional "start reload" animation time)
        yield return new WaitForSeconds(0.2f);

        while (currentClip < clipSize && reserveAmmo > 0)
        {
            // If the player interrupted the reload by firing, exit the loop
            if (!isReloading) yield break;

            Debug.Log("Inserting rocket...");

            // Wait for the time it takes to insert ONE rocket
            yield return new WaitForSeconds(reloadTime);

            // Double check interrupt again after the wait
            if (!isReloading) yield break;

            currentClip++;
            reserveAmmo--;

            Debug.Log($"Current Clip: {currentClip}");
        }

        isReloading = false;
        Debug.Log("Full Reload Complete!");
    }

    void Fire()
    {
        Quaternion rocketRotation = Camera.main.transform.rotation * Quaternion.Euler(90, 0, 0);
        GameObject rocket_clone = Instantiate(rocket, rocketspawn.transform.position, rocketRotation);

        rocket_clone.SetActive(true);
        Rigidbody rb = rocket_clone.GetComponent<Rigidbody>();

        // Using linearVelocity (Unity 2023+) for more consistent projectile speed
        rb.linearVelocity = rocketspawn.transform.forward * rocketSpeed;

        currentClip--;
        isFiringCooldown = true;
        StartCoroutine(FireCooldownTimer());

        // Auto-reload if empty
        if (currentClip <= 0 && reserveAmmo > 0)
        {
            StartCoroutine(ReloadOneByOne());
        }
    }

    //IEnumerator Reload()
    //{
        //isReloading = true;
        //Debug.Log("Reloading...");

        //yield return new WaitForSeconds(reloadTime);

        // Calculate how many bullets we need to fill the clip
        //int amountNeeded = clipSize - currentClip;

        // If we have enough in reserves to fill it
        //if (reserveAmmo >= amountNeeded)
        //{
            //currentClip += amountNeeded;
            //reserveAmmo -= amountNeeded;
        //}
        //else // If we have some ammo, but not enough for a full clip
        //{
            //currentClip += reserveAmmo;
            //reserveAmmo = 0;
        //}

        //isReloading = false;
        //Debug.Log("Reload Complete!");
    //}

    IEnumerator FireCooldownTimer()
    {
        yield return new WaitForSeconds(fireRate);
        isFiringCooldown = false;
    }
}