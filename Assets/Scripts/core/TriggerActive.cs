using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/**
 * ´¥·¢¼¤»î
 */
public class TriggerActive : MonoBehaviour
{



    public List<GameObject> targets = new List<GameObject>(4);


    private void Start()
    {

        foreach (GameObject target in targets)
        {
            target.SetActive(false);
        }

    }



    void OnCollisionEnter(Collision collision)
    {

        TryTriggerActive(collision.gameObject);

    }





    void OnTriggerEnter(Collider other)
    {

        TryTriggerActive(other.gameObject);
    }

    private void TryTriggerActive(GameObject triggerObj) {
        if (triggerObj.CompareTag("Player"))
        {
            foreach (GameObject target in targets)
            {
                target.SetActive(true);
                DelayDestroy();
            }
        }
    }


    private void DelayDestroy() { 
        Destroy(gameObject,1.0f);
    }

}