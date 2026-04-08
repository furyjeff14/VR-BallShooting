using UnityEngine;

public class Ball : MonoBehaviour
{
    private Vector3 initialPos;
    private Rigidbody rBody;

    private void Start()
    {
        rBody = GetComponent<Rigidbody>();
        initialPos = transform.position;
    }

    private void OnTriggerStay(Collider other)
    {
        Debug.Log("On trigger stay with: " + other.gameObject.name);
        //Set only the ball can be grabbed
        if (other.CompareTag(StringConstants.OutOfBoundsTag))
        {
            rBody.linearVelocity = Vector3.zero;
            rBody.angularVelocity = Vector3.zero;
            transform.position = initialPos;
        }
    }

}
