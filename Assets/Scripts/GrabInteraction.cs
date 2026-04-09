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
    private float forceMultiplier = 1.3f; // Adjust this value to increase/decrease throw strength

    public float followForce = 50f;
    public float velocityDamping = 0.95f;
    public float holdDrag = 2f;

    private void OnTriggerStay(Collider other)
    {
        //Set only the ball can be grabbed
        if (heldObject == null && other.CompareTag(StringConstants.BallTag))
        {
            if (grabAction.action.ReadValue<float>() > 0.4f)
            {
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
        float grip = grabAction.action.ReadValue<float>();

        if (heldObject != null && grip < 1f)
        {
            ReleaseObject();
        }

        currentVelocity = ((transform.position - lastPosition) / Time.deltaTime) * forceMultiplier;

        Quaternion deltaRotation = transform.rotation * Quaternion.Inverse(lastRotation);
        deltaRotation.ToAngleAxis(out float angle, out Vector3 axis);
        if (angle > 180f) angle -= 360f;

        currentAngularVelocity = axis * angle * Mathf.Deg2Rad / Time.deltaTime;

        lastPosition = transform.position;
        lastRotation = transform.rotation;

        if (heldObject != null)
        {
           // Vector3 targetPosition = transform.position + transform.forward * 0.15f;
          //  Vector3 direction = targetPosition - heldRigidbody.position;

            // Apply spring force
           // heldRigidbody.AddForce(direction * followForce, ForceMode.Acceleration);

            // Damp velocity for stability
            //heldRigidbody.linearVelocity *= velocityDamping;
        }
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
