using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CajaSpawner : MonoBehaviour
{
    public float startYValue;

    void Start()
    {
        LocateBoxAtRandomPosition();
    }

    public void LocateBoxAtRandomPosition()
    {
        float[] posicionesX = { -2f, 0f, 2f };
        float newX = posicionesX[Random.Range(0, posicionesX.Length)];
        transform.position = new Vector3(newX, startYValue, transform.position.z);
    }
}
