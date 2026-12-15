using UnityEngine;
using UnityEngine.InputSystem;

public class Piece : MonoBehaviour
{
    public float fallInterval = 1f; // seconds between each step down
    float timer;
    [HideInInspector] public Spawner spawner;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.leftArrowKey.wasPressedThisFrame && transform.position.x > 1)
        {
            transform.position += Vector3.left;
        }

        if (Keyboard.current.rightArrowKey.wasPressedThisFrame && transform.position.x < 5)
        {
            transform.position += Vector3.right;
        }
        
        timer += Time.deltaTime;

        if (timer >= fallInterval)
        {
            timer -= fallInterval;

            if (transform.position.y > 1)
                transform.position += Vector3.down;
            else
            {
                enabled = false; // stop script (Update no longer runs)
                spawner.SpawnPiece();
            }
        }   
    }
}