using UnityEngine;

public class Grid
{
    public int width = 6;
    public int height = 12;
    public int depth = 10;
    GameObject[,,] cells;

    public Grid()
    {
        cells = new GameObject[width, height, depth];
    }

    public bool IsFilled(int x, int y)
    {
        return cells[x, y, 0] != null;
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
                ClearRow(y);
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

    private void ClearCell(int x, int y)
    {
        if (cells[x, y, 0] == null)
            return;
        cells[x, y, 0].transform.position += Vector3.forward;
        cells[x, y, 1] = cells[x, y, 0];
        cells[x, y, 0] = null;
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
        cells = new GameObject[width, height, depth];
    }
}