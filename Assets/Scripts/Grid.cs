using UnityEngine;
using Object = UnityEngine.Object;

public class Grid
{
    public int width = 6;
    public int height = 12;
    public int depth = 9;
    GameObject[,,] cells;

    private ScoreManager _scoreManager;

    public Grid(ScoreManager scoreManager)
    {
        cells = new GameObject[width, height, depth];
        _scoreManager = scoreManager;
    }

    public bool IsFilled(int x, int y)
    {
        return cells[x, y, 0] != null;
    }

    public void PlacePiece(Piece piece)
    {
        _scoreManager.ScorePiece();
        Vector3 piecePosition = piece.transform.position;

        foreach (Transform block in piece.transform)
        {
            Vector3 offset = block.position - piecePosition;

            int cellX = piece.x + Mathf.RoundToInt(offset.x);
            int cellY = piece.y + Mathf.RoundToInt(offset.y);

            if (cellX < 0 || cellX >= width || cellY < 0 || cellY >= height)
                continue;

            cells[cellX, cellY, 0] = block.gameObject;
        }
    }

    private void CleanEmptyObjects()
    {
        foreach (Piece piece in Object.FindObjectsByType<Piece>())
        {
            if (piece.transform.childCount == 0)
                Object.Destroy(piece.gameObject);
        }
    }

    private void MoveDownAboveHeight(int rowHeight)
    {
        for (int y = rowHeight + 1; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                if (cells[x, y, 0] == null)
                    continue;
                cells[x, y, 0].transform.position += Vector3.down;
                cells[x, y - 1, 0] = cells[x, y, 0];
                cells[x, y, 0] = null;
            }
        }
    }

    public void TryClearRows()
    {
        int[] rowsCleared = new int[height];
        int nbRowsCleared = 0;
        
        for (int y = 0; y < height; y++)
        {
            bool rowFull = true;
            for (int x = 0; x < width; x++)
            {
                if (cells[x, y, 0] == null)
                {
                    rowFull = false;
                    break;
                }
            }

            if (rowFull)
            {
                bool rowCleared = ClearRow(y);
                if (rowCleared)
                    rowsCleared[nbRowsCleared++] = y;
            }
        }
        
        if (nbRowsCleared > 0)
            CleanEmptyObjects();

        for (int i = nbRowsCleared - 1; i >= 0; i--)
        {
            MoveDownAboveHeight(rowsCleared[i]);
        }
    }

    private (int z, int y) ClearCell(int x, int y)
    {
        if (cells[x, y, 0] == null)
            return (0, 0);
        
        // Dim black
        Renderer r = cells[x, y, 0].GetComponent<Renderer>();
        r.material.color = Color.Lerp(r.material.color, Color.black, 0.6f);
        
        // Push back everything and retrieve gravity check index
        int floatCheckIndex = -1;
        for (int z = depth - 2; z >= 0; z--)
        {
            if (cells[x, y, z] == null)
                continue;
            if (floatCheckIndex == -1)
                floatCheckIndex = z + 1;
            cells[x, y, z].transform.position += Vector3.forward;
            cells[x, y, z + 1] = cells[x, y, z];
            cells[x, y, z] = null;
        }

        // Apply gravity
        if (y == 0)
            return (floatCheckIndex, y);
        int newY = y;
        while (newY > 0 && cells[x, newY - 1, floatCheckIndex] == null)
            newY--;
        int deltaY = y - newY;
        if (deltaY == 0)
            return (floatCheckIndex, y);
        cells[x, y, floatCheckIndex].transform.position += deltaY * Vector3.down;
        cells[x, newY, floatCheckIndex] = cells[x, y, floatCheckIndex];
        cells[x, y, floatCheckIndex] = null;
        return (floatCheckIndex, newY);
    }

    public bool ClearRow(int y)
    {
        if (cells[0, y, depth - 1] != null)
            return false;
        int rowY = 0;
        int rowZ = 0;
        for (int x = 0; x < width; x++)
        {
            (rowZ, rowY) = ClearCell(x, y);
        }
        
        _scoreManager.ScoreRow(rowY, rowZ);

        return true;
    }

    public void ResetGrid()
    {
        cells = new GameObject[width, height, depth];
    }
}