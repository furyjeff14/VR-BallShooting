using UnityEngine;
using UnityEngine.InputSystem;

public class Ball : MonoBehaviour
{
    private Vector3 initialPos;
    private Rigidbody rb;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        initialPos = transform.position;
    }

    //For debug
    /*private void Update()
    {
        if(Keyboard.current.eKey.wasPressedThisFrame)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            transform.position = initialPos;
        }
    }*/

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag(StringConstants.OutOfBoundsTag))
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            transform.position = initialPos;
        }
    }
}
