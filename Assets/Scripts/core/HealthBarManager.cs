using UnityEngine;
using System.Collections.Generic;

public class HealthBarManager : MonoBehaviour
{

    public GameObject worldCanvas;

    public GameObject healthBarPrefab;



    private static HealthBarManager instance;
    public static HealthBarManager Instance => instance;


    


    void Awake()
    {
        instance = this;


    }


    public GameObject CreateHealthBar(GameObject target, int maxHealth)
    {

        GameObject healthBarObj = Instantiate(healthBarPrefab, target.transform.position + new Vector3(0,3,0), Quaternion.identity);

        healthBarObj.transform.SetParent(worldCanvas.transform);


        healthBarObj.name = "healthBarObj_"+target.name;

        FloatingHealthBar healthBar = healthBarObj.GetComponent<FloatingHealthBar>();
        healthBar.Initialize(target.transform, maxHealth);

        return healthBar.gameObject;
    }

    




}