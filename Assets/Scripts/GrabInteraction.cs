using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class GrabInteraction : MonoBehaviour
{
    public InputActionProperty grabAction;
    private GameObject heldObject;
    private Rigidbody heldRigidbody;

    private Vector3 lastPosition;
    private Quaternion lastRotation;
    private Vector3 currentVelocity;
    private Vector3 currentAngularVelocity;
    private float forceMultiplier = 1.5f; // Adjust this value to increase/decrease throw strength

    private void OnTriggerStay(Collider other)
    {
        Debug.Log("On trigger stay with: " + other.gameObject.name);
        //Set only the ball can be grabbed
        if (heldObject == null && other.CompareTag(StringConstants.BallTag))
        {
            if (grabAction.action.ReadValue<float>() > 0.4f)
            {
                Debug.Log("Grabbing object");
                GrabObject(other.gameObject);
            }
        }
    }

    private void OnEnable()
    {
        grabAction.action.Enable();
    }

    private void OnDisable()
    {
        grabAction.action.Disable();
    }

    private void Update()
    {
        //Debug.Log("grip button: " + grabAction.action.ReadValue<float>());
        if (heldObject != null && grabAction.action.ReadValue<float>() < 0.2f)
        {
            ReleaseObject();
        }

        // Compute velocity
        currentVelocity = ((transform.position - lastPosition) / Time.deltaTime) * forceMultiplier;

        // Compute angular velocity in radians/sec
        Quaternion deltaRotation = transform.rotation * Quaternion.Inverse(lastRotation);
        deltaRotation.ToAngleAxis(out float angle, out Vector3 axis);
        if (angle > 180f) angle -= 360f; // wrap angle
        currentAngularVelocity = axis * angle * Mathf.Deg2Rad / Time.deltaTime;

        // Store last frame values
        lastPosition = transform.position;
        lastRotation = transform.rotation;
    }

    private void GrabObject(GameObject obj)
    {
        heldObject = obj;
        heldRigidbody = obj.GetComponent<Rigidbody>();
        heldRigidbody.isKinematic = true;

        obj.transform.SetParent(transform);
        obj.transform.localPosition = Vector3.zero;  // snap to hand
        obj.transform.localRotation = Quaternion.identity;
    }

    private void ReleaseObject()
    {
        heldObject.transform.SetParent(null);
        heldRigidbody.isKinematic = false;

        // Apply hand velocity
        heldRigidbody.linearVelocity = currentVelocity;
        heldRigidbody.angularVelocity = currentAngularVelocity;

        heldObject = null;
        heldRigidbody = null;
    }

}
