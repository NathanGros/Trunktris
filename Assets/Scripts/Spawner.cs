using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject piecePrefab;
    public Vector3 spawnPosition = new Vector3(3, 10, 1);
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SpawnPiece();
    }

    public void SpawnPiece()
    {
        GameObject newPiece = Instantiate(piecePrefab, spawnPosition, Quaternion.identity);
        newPiece.GetComponent<Piece>().spawner = this; // tell the piece who spawned it
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
