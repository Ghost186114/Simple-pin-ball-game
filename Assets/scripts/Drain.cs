using System;
using UnityEngine;

public class Drain : MonoBehaviour
{

    public static event Action<Rigidbody2D> OnBallDrained;


    private void OnTriggerEnter2D(Collider2D other)
    {
        
        if (other.CompareTag("Ball"))
        {

            OnBallDrained?.Invoke(other.attachedRigidbody);
        }
    }
}