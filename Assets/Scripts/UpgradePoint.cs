using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(Rigidbody))]
public class UpgradePoint : MonoBehaviour/*, IPointerClickHandler*/
{
    /*[SerializeField] private float maxDuration = 6f;
    [SerializeField] float gravity = 9.81f;
    [SerializeField] bool alignToSurface = true;   // keeps the object's "up" pointing away from the planet

    
    Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;   // turn off Unity's default downward gravity
    }

    public void OnPointerClick(PointerEventData e)
    {
        GameManager.Instance.AddPoints(100);
        Destroy(this.gameObject);
    }

    void FixedUpdate()
    {
        maxDuration -= Time.deltaTime;
        //Debug.Log("TIME:" +  maxDuration);
        if (maxDuration <= 0) Destroy(this.gameObject);

        if (Planet.Instance == null) return;

        Vector3 toPlanet = Planet.Instance.transform.position - rb.position;
        Vector3 down = toPlanet.normalized;

        rb.AddForce(down * gravity, ForceMode.Acceleration);

        if (alignToSurface)
        {
            Quaternion target = Quaternion.FromToRotation(transform.up, -down) * rb.rotation;
            rb.MoveRotation(Quaternion.Slerp(rb.rotation, target, 10f * Time.fixedDeltaTime));
        }
    }

    public void LaunchInDirection(Vector3 direction, float launchForce = 7f)
    {
        // Ensure the object has a Rigidbody component
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            // Apply force in the specified direction
            rb.AddForce(direction.normalized * launchForce, ForceMode.Impulse);
        }
        else
        {
            Debug.LogWarning("Item does not have a Rigidbody component.");
        }
    }
    */
}
