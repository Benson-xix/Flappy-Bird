using UnityEngine;

public class DragonScript2 : MonoBehaviour
{
    public LogicScript logic;

    void Start()
    {
        GameObject logicGO = GameObject.FindGameObjectWithTag("Logic");
        if (logicGO == null)
        {
            return;
        }
        logic = logicGO.GetComponent<LogicScript>();
        if (logic == null)
        {
        }
    }

    

    private void OnCollisionEnter2D(Collision2D collision)
    {
        
        if (collision.gameObject.layer == 3)
        {
            logic.addScore(-1);
            deleteObject();
        }
    }


    private void deleteObject()
    {
        Destroy(gameObject);         
    }
}
