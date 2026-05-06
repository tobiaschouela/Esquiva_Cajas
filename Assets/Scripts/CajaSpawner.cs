using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CajaSpawner : MonoBehaviour
{
     int randmomNumber;
     public float startYValue;

    // Start is called before the first frame update
    void Start()
    {
        LocateBoxAtRandomPosition();
    }

    public void LocateBoxAtRandomPosition()
    {
       Vector3 currentPosition=transform.position;
       float newX = 0f;
       randmomNumber = Random.Range(0,3); 
       if (randmomNumber==0){
          newX = -2f;
       }else if(randmomNumber==1){
          newX = 0f;
       }else if (randmomNumber==2){
          newX = 2f;
       }
       currentPosition.x = newX;
       currentPosition.y = startYValue;
       transform.position = currentPosition;
    }
}
