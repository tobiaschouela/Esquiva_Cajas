using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CajaCollision : MonoBehaviour
{
    public float speedIncrement = 0.5f;

    void OnCollisionEnter(Collision col)
    {
        Debug.Log("Caja colisionó con: " + col.gameObject.tag);

        if (col.gameObject.CompareTag("Piso"))
        {
            CajaMovement mov = GetComponent<CajaMovement>();
            if (mov != null)
            {
                mov.speed += speedIncrement;
                Debug.Log("Nueva velocidad: " + mov.speed);
            }
            else
            {
                Debug.LogError("CajaMovement no encontrado en " + gameObject.name);
            }

            CajaSpawner spawner = GetComponent<CajaSpawner>();
            if (spawner != null)
            {
                spawner.LocateBoxAtRandomPosition();
            }
            else
            {
                Debug.LogError("CajaSpawner no encontrado en " + gameObject.name);
            }
        }
    }
}
