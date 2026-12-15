using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject piecePrefab;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Instantiate(piecePrefab, new Vector3(3, 10, 1), Quaternion.identity);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
