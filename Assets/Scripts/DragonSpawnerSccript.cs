using UnityEngine;
using static UnityEngine.Audio.ProcessorInstance;

public class DragonSpawnerSccript : MonoBehaviour
{
    public GameObject dragon;
    public float spawnRate = 2;
    private float timer = 0;
    public float heightOffset = 10;
    private LogicScript logic;

    void Start()
    {
        GameObject logicGO = GameObject.FindGameObjectWithTag("Logic");
        if (logicGO != null)
        {
            logic = logicGO.GetComponent<LogicScript>();
        }
    }


    void Update()
    {
       
        if (logic != null && logic.isGameOver())
        {
            return;
        }

        if (timer < spawnRate)
        {
            timer = timer + Time.deltaTime;
        }
        else
        {
            SpawnDragon();
            timer = 0;
        }
    }

    void SpawnDragon()
    {

        float lowestPoint = transform.position.y - heightOffset;
        float highestPoint = transform.position.y + heightOffset;

        Instantiate(dragon, new Vector3(transform.position.x, Random.Range(lowestPoint, highestPoint), 0), transform.rotation);
    }
}
