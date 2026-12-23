using UnityEngine;

public class ChangeColorTopCollisionDetector : TopCollisionDetector
{

    public Material newMaterial;

    private int triggerTimes = 0;

    public int maxTriggerTimes = 1;

    protected override void OnCollisionTop(GameObject target) {


        Debug.Log("OnCollisionTop ============================");

        if (triggerTimes >= maxTriggerTimes) {
            return;
        }
        triggerTimes++;

        ChangeMaterial();

        AvatarBattleUnit battleUnit = target.GetComponent<AvatarBattleUnit>();
        if (battleUnit != null) {
            Debug.Log("HighJump ============================");
            battleUnit.HighJump();
            //gameObject.GetComponent<Animator>().SetTrigger("jump");
        }

    }


    private void ChangeMaterial() { 

        GetComponent<MeshRenderer>().material = newMaterial;
        Debug.Log("change color.................");
    }

}


