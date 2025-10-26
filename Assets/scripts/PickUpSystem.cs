using UnityEngine;

public class PickUpSystem : MonoBehaviour
{
    public float pickupRange = 3f;           // How far to look for objects
    public Transform holdPosition;           // Empty object in front of player
    private GameObject heldObject;
    public float throwForce = 5f;            // How strong the throw is

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (heldObject == null)
                PickClosestObject();
            else
                DropObject();
        }

        if (heldObject != null)
        {
            // Keep object at HoldPoint
            heldObject.transform.position = holdPosition.position;
            heldObject.transform.rotation = holdPosition.rotation;
        }
    }

    void PickClosestObject()
    {
        Collider[] colliders = Physics.OverlapSphere(transform.position, pickupRange);
        float closestDistance = Mathf.Infinity;
        GameObject closest = null;

        foreach (Collider col in colliders)
        {
            if (col.CompareTag("Pickable"))
            {
                float dist = Vector3.Distance(transform.position, col.transform.position);
                if (dist < closestDistance)
                {
                    closestDistance = dist;
                    closest = col.gameObject;
                }
            }
        }

        if (closest != null)
        {
            heldObject = closest;
            Rigidbody rb = heldObject.GetComponent<Rigidbody>();
            if (rb != null)
                rb.isKinematic = true;

            heldObject.transform.position = holdPosition.position;
            heldObject.transform.parent = holdPosition;

            Debug.Log("Picked up: " + heldObject.name);
        }
        else
        {
            Debug.Log("No pickable objects nearby");
        }
    }

    void DropObject()
    {
        if (heldObject == null) return;

        Rigidbody rb = heldObject.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = false;
            // Apply forward throw force
            rb.AddForce(transform.forward * throwForce, ForceMode.VelocityChange);
        }

        heldObject.transform.parent = null;
        Debug.Log("Dropped: " + heldObject.name);
        heldObject = null;
    }

    // Optional: visualize the pickup range
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, pickupRange);
    }
}
