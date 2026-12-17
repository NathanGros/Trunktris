using UnityEngine;

public class Grid
{
    public int width = 6;
    public int height = 12;
    GameObject[,] cells;

    public Grid()
    {
        cells = new GameObject[width, height];
    }

    public bool IsFilled(int x, int y)
    {
        return cells[x, y] != null;
    }

    public void PlacePiece(Piece piece)
    {
        Vector3 piecePosition = piece.transform.position;

        foreach (Transform block in piece.transform)
        {
            Vector3 offset = block.position - piecePosition;

            int cellX = piece.x + Mathf.RoundToInt(offset.x);
            int cellY = piece.y + Mathf.RoundToInt(offset.y);

            if (cellX < 0 || cellX >= width || cellY < 0 || cellY >= height)
                continue;

            cells[cellX, cellY] = block.gameObject;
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

    public void TryClearRows()
    {
        bool hasClearedRow = false;
        for (int y = 0; y < height; y++)
        {
            bool rowFull = true;
            for (int x = 0; x < width; x++)
            {
                if (cells[x, y] == null)
                {
                    rowFull = false;
                    break;
                }
            }

            if (rowFull)
            {
                ClearRow(y);
                hasClearedRow = true;
            }
        }
        if (hasClearedRow)
            CleanEmptyObjects();
    }

    private void ClearCell(int x, int y)
    {
        if (cells[x, y] == null)
            return;
        Object.Destroy(cells[x, y]);
        cells[x, y] = null;
    }

    public void ClearRow(int y)
    {
        for (int x = 0; x < width; x++)
        {
            ClearCell(x, y);
        }
    }

    public void ResetGrid()
    {
        cells = new GameObject[width, height];
    }
}