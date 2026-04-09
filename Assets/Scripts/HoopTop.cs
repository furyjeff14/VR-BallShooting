using System;
using System.Collections.Generic;
using UnityEngine;

public class HoopTop : MonoBehaviour
{
    public HashSet<GameObject> validBalls = new HashSet<GameObject>();

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(StringConstants.BallTag))
        {
            validBalls.Add(other.gameObject);
        }
    }
}
