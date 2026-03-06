using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;

public class Shooting : MonoBehaviour
{
    public GameObject rocket;
    public GameObject rocketspawn;
    public float rocketSpeed;
    public float fireRate;
    public float maxRocket;
    

    bool cooldown = false;
   
    

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButton(0) && maxRocket > 0 && !cooldown)
        {
            Quaternion rocketRotation = Camera.main.transform.rotation * Quaternion.Euler(90, 0, 0);
            GameObject rocket_clone = Instantiate(rocket, rocketspawn.transform.position, rocketRotation);
            rocket_clone.SetActive(true);
            Rigidbody rb = rocket_clone.GetComponent<Rigidbody>();
            rb.AddForce(rocketspawn.transform.forward * rocketSpeed);
            maxRocket -= 1;
            cooldown = true;
            StartCoroutine(cooldown_timer());
        }
    }
    IEnumerator cooldown_timer()
    {
        yield return new WaitForSeconds(fireRate);
        cooldown = false;
    }
}
