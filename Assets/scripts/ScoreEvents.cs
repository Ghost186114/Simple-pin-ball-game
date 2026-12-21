using System;
using UnityEngine;

public class ScoreEvents : MonoBehaviour
{
    // Event for when points are scored. The int parameter represents the number of points scored.
    public static event Action<int> OnPointsScored;

    // Method to invoke the OnPointsScored event. This can be called from other scripts when points are scored.
    public static void AddPoints(int points)
    {
        OnPointsScored?.Invoke(points);
    }

}
