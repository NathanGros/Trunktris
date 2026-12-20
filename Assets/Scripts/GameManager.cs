using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    public Piece[] piecePrefabs;
    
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
        Vector3 spawnPosition = new Vector3(0.5f + prefab.spawnX, 0.5f + prefab.spawnY, 1.5f);
        _currentPiece = Instantiate(prefab, spawnPosition, Quaternion.identity);
        _currentPiece.x = prefab.spawnX;
        _currentPiece.y = prefab.spawnY;
        _currentPiece.setType(type);
        if (_currentPiece.IsPositionIllegal(_grid))
        {
            foreach (Piece piece in FindObjectsByType<Piece>())
            {
                if (piece == _currentPiece)
                    continue;
                Destroy(piece.gameObject);
            }
            _grid.ResetGrid();
        }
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

        if (Keyboard.current.upArrowKey.wasPressedThisFrame)
        {
            _currentPiece.RotateClockwise(_grid);
        }
        
        if (Keyboard.current.downArrowKey.wasPressedThisFrame)
        {
            if (_currentPiece.CanFall(_grid))
                _currentPiece.Fall();
        }
        
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            while (_currentPiece.CanFall(_grid))
                _currentPiece.Fall();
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
                _grid.TryClearRows();
                SpawnPiece();
            }
        }
    }
}
