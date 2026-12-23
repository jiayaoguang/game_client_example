using UnityEngine;


public class PrefabManager : MonoBehaviour
{

    public readonly GameObject playerPrefab;
    public readonly GameObject bulletPrefab;

    public readonly GameObject enemyBulletPrefab;

    public readonly GameObject borderPrefab;

    public readonly GameObject myMotionPrefab;
    public readonly GameObject enemyMotionPrefab;
    public readonly GameObject sysMotionPrefab;


    public GameObject bombPrefab;


    public readonly GameObject enemySpanMotionPrefab;
    public readonly GameObject spanMotionPrefab;


    public readonly GameObject blueGo;
    public readonly GameObject redGo;

    public readonly GameObject greyGo;




    private static PrefabManager instance;
    public static PrefabManager Instance => instance;


    public GameObject explosionPrefab;

    public GameObject bigFirePrefab;


    public PrefabManager()
    {

        //playerPrefab = Resources.Load<GameObject>("Prefabs/Player");
        //bulletPrefab = Resources.Load<GameObject>("Prefabs/Bullet");
        //enemyBulletPrefab = Resources.Load<GameObject>("Prefabs/EnemyBullet");
        //borderPrefab = Resources.Load<GameObject>("Prefabs/BorderCube");

        //myMotionPrefab = Resources.Load<GameObject>("Prefabs/MyMotion");
        //enemyMotionPrefab = Resources.Load<GameObject>("Prefabs/EnemyMotion");
        //sysMotionPrefab = Resources.Load<GameObject>("Prefabs/SysMotion");


        //enemySpanMotionPrefab = Resources.Load<GameObject>("Prefabs/EnemySpanMotion");
        //spanMotionPrefab = Resources.Load<GameObject>("Prefabs/SpanMotion");
        //// BorderCube



        //blueGo = Resources.Load<GameObject>("Prefabs/BlueSphere");
        //redGo = Resources.Load<GameObject>("Prefabs/RedSphere");

        //greyGo = Resources.Load<GameObject>("Prefabs/GreySphere");

        //Hovl Studio\Procedural fire\Prefabs

        //explosionPrefab = Resources.Load<GameObject>("Hovl Studio/Procedural fire/Prefabs/Explosion.prefab");

        

    }


    void Awake()
    {
        instance = this;

        bombPrefab = Resources.Load<GameObject>("Prefabs/bomb");
    }



    public GameObject CreateExplosion()
    {
        //Debug.Log("explosionPrefab : " + explosionPrefab + " : " + (explosionPrefab == null));

        GameObject gameObject = GameObject.Instantiate(explosionPrefab);

        return gameObject;

    }


    
    public GameObject CreateBigFire() { 
       

        GameObject gameObject = GameObject.Instantiate(bigFirePrefab);

        return gameObject;

    }


    public GameObject CreateBomb()
    {


        GameObject gameObject = GameObject.Instantiate(bombPrefab);

        return gameObject;

    }

    
 
}

