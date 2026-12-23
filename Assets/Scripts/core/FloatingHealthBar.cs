using UnityEngine;
using UnityEngine.UI;

public class FloatingHealthBar : MonoBehaviour
{
    public Image fillImage;
    public int maxHealth = 100;
    private int currentHealth;
    private Transform target;
    private Camera mainCamera;

    public void Initialize(Transform target, int maxHealth)
    {
        this.target = target;
        this.maxHealth = maxHealth;
        currentHealth = maxHealth;
        UpdateHealthBar(maxHealth);
        mainCamera = Camera.main;
        
    }

    //放到目标对象上更新
    //void Update()
    //{
    //    if (target != null)
    //    {
    //        transform.position = target.position + new Vector3(0,8,0);
    //        //transform.LookAt(transform.position + mainCamera.transform.rotation * Vector3.forward,
    //        //                 mainCamera.transform.rotation * Vector3.up);
    //    }
    //}

    public void TakeDamage(int damage)
    {


        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        UpdateHealthBar(currentHealth);

        Debug.Log("currentHealth : " + currentHealth);
    }

    public void UpdateHealthBar(int currentHealth)
    {
        fillImage.fillAmount = ((float)currentHealth) / maxHealth;


        //Debug.Log("fillImage.fillAmount :" + fillImage.fillAmount);

    }


   
    

}