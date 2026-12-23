using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/**
 * ÑÓ³ÙÏú»Ù
 */
public class DelayDestroy : MonoBehaviour
{

    public float aliveTime = 10.0f;

    void Start()
    {
        Destroy(gameObject,aliveTime);
    }

   
}
