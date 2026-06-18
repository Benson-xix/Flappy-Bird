using UnityEngine;

public class PipeSpawnerScript : MonoBehaviour
{

    public GameObject pipe;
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
        Spawnpipe();
    }


    void Update()
    {
     
        if (logic != null && logic.isGameOver())
        {
            return;
        }

        if(timer < spawnRate)
        {
            timer = timer + Time.deltaTime;
        } else
        {
            Spawnpipe();
            timer = 0;
        }
    }

    void Spawnpipe()
    {

        float lowestPoint = transform.position.y - heightOffset;
        float highestPoint = transform.position.y + heightOffset;

        Instantiate(pipe, new Vector3(transform.position.x, Random.Range(lowestPoint, highestPoint), 0), transform.rotation);
    }
}
