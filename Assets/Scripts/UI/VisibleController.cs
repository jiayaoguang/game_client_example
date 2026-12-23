using UnityEngine;

public class VisibleController : MonoBehaviour 
{
    public bool showOnPC = false;

    public void Start() {

        if (Application.isMobilePlatform || showOnPC)
        {
            this.gameObject.SetActive(true);
        }
        else
        {
            this.gameObject.SetActive(false);
        }

    }

}