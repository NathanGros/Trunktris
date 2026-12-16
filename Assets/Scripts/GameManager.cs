using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    public Piece[] piecePrefabs;
    public Vector3 spawnPosition = new Vector3(3, 10, 1);
    
    public float fallInterval = 1f;
    private float _timer;
    
    private Piece _currentPiece;
    
    private Grid _grid;
    
    void Start()
    {
        _grid = new Grid();
        SpawnPiece();
    }
    
    private void SpawnPiece()
    {
        int typeId = Random.Range(0, piecePrefabs.Length);
        Piece prefab = piecePrefabs[typeId];
        PieceType type = prefab.type;
        _currentPiece = Instantiate(prefab, spawnPosition, Quaternion.identity);
        _currentPiece.x = 2;
        _currentPiece.y = 9;
        _currentPiece.type = type;
    }

    private void Update()
    {
        if (Keyboard.current.leftArrowKey.wasPressedThisFrame)
        {
            _currentPiece.MoveLeft(_grid);
        }

        if (Keyboard.current.rightArrowKey.wasPressedThisFrame)
        {
            _currentPiece.MoveRight(_grid);
        }
        
        _timer += Time.deltaTime;

        if (_timer >= fallInterval)
        {
            _timer -= fallInterval;
            
            if (_currentPiece.CanFall(_grid))
                _currentPiece.Fall();
            else
            {
                _grid.PlacePiece(_currentPiece);
                SpawnPiece();
            }
        }
    }
}
