using System;
using UnityEngine;

public class RingScore : MonoBehaviour
{
    public BoxCollider scoreTrigger;

    public Action OnScore;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(StringConstants.BallTag))
        {
            OnScore?.Invoke();
        }
    }
}
