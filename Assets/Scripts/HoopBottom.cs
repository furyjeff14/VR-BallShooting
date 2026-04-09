using System;
using UnityEngine;

public class HoopBottom : MonoBehaviour
{
    public HoopTop topHoop;
    public Action OnScore;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(StringConstants.BallTag))
        {
            // Only score if ball came from top
            if (topHoop.validBalls.Contains(other.gameObject))
            {
                topHoop.validBalls.Remove(other.gameObject);

                OnScore?.Invoke();
            }
        }
    }
}