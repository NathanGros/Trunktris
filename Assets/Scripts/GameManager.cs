using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class GameManager : MonoBehaviour
{
    public Piece[] piecePrefabs;
    
    public float fallInterval = 1f;
    private float _timer;
    
    private Piece _currentPiece;
    private Piece _nextPiece;
    
    private Grid _grid;
    
    private ScoreManager _scoreManager;
    public TMP_Text scoreText;
    
    void Start()
    {
        _scoreManager = new ScoreManager(scoreText);
        _grid = new Grid(_scoreManager);
        SpawnNextPiece();
        SpawnPiece();
    }

    private Piece NewRandomPrefab()
    {
        int typeId = Random.Range(0, piecePrefabs.Length);
        Piece prefab = piecePrefabs[typeId];
        PieceType type = prefab.type;
        Piece piece = Instantiate(prefab, new Vector3(), Quaternion.identity);
        piece.setType(type);
        return piece;
    }

    private void SpawnNextPiece()
    {
        _nextPiece = NewRandomPrefab();
        Vector3 position = new Vector3(0.5f, -2.5f, -0.5f);
        _nextPiece.transform.position = position;
    }
    
    private void SpawnPiece()
    {
        _currentPiece = _nextPiece;
        Vector3 spawnPosition = new Vector3(0.5f + _currentPiece.spawnX, 0.5f + _currentPiece.spawnY, 1.5f);
        _currentPiece.transform.position = spawnPosition;
        _currentPiece.x = _currentPiece.spawnX;
        _currentPiece.y = _currentPiece.spawnY;
        if (_currentPiece.IsPositionIllegal(_grid))
        {
            foreach (Piece piece in FindObjectsByType<Piece>())
            {
                if (piece == _currentPiece)
                    continue;
                Destroy(piece.gameObject);
            }
            _grid.ResetGrid();
            _scoreManager.ResetScore();
        }
        SpawnNextPiece();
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
