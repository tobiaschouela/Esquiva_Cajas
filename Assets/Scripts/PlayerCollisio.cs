using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCollisio : MonoBehaviour
{
    void OnCollisionEnter(Collision col)
    {
        if (col.gameObject.CompareTag("Caja"))
        {
            CajaMovement[] cajas = FindObjectsOfType<CajaMovement>();
            foreach (CajaMovement caja in cajas)
            {
                caja.enabled = false;
            }

            GameTimer timer = FindObjectOfType<GameTimer>();
            if (timer != null)
            {
                timer.StopTimer();
            }

            Destroy(gameObject);
        }
    }
}