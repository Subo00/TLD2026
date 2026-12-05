using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(Rigidbody))]
public class UpgradePoint : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private float maxDuration = 6f;
    public void OnPointerClick(PointerEventData e)
    {
        GameManager.Instance.AddPoints();
        Destroy(this.gameObject);
    }

    private void Update()
    {
        maxDuration -= Time.deltaTime;
        //Debug.Log("TIME:" +  maxDuration);
        if (maxDuration <= 0) Destroy(this.gameObject);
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
}
