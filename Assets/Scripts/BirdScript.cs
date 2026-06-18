using UnityEngine;
using UnityEngine.InputSystem;

public class BirdScript : MonoBehaviour
{
    public Rigidbody2D myRigidbody;
    public float flapStregnth;
    public LogicScript logic;
    public bool isAlive = true;

    void Start()
    {

        logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();
    }

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame && isAlive == true)
        {
            myRigidbody.linearVelocity = Vector2.up * flapStregnth;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        logic.addCollision();

      
        if (logic.isGameOver())
        {
            isAlive = false;
        }
    }
}
