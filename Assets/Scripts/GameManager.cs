using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    public Piece piecePrefab;
    public Vector3 spawnPosition = new Vector3(3, 10, 1);
    
    public float fallInterval = 1f;
    private float _timer;
    
    private Piece _currentPiece;
    
    void Start()
    {
        SpawnPiece();
    }
    
    private void SpawnPiece()
    {
        _currentPiece = Instantiate(piecePrefab, spawnPosition, Quaternion.identity);
    }

    private void Update()
    {
        if (Keyboard.current.leftArrowKey.wasPressedThisFrame)
        {
            _currentPiece.MoveLeft();
        }

        if (Keyboard.current.rightArrowKey.wasPressedThisFrame)
        {
            _currentPiece.MoveRight();
        }
        
        _timer += Time.deltaTime;

        if (_timer >= fallInterval)
        {
            _timer -= fallInterval;
            
            if (_currentPiece.CanFall())
                _currentPiece.Fall();
            else
                SpawnPiece();
        }
    }
}
