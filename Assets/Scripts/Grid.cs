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

    public void ResetGrid()
    {
        cells = new GameObject[width, height];
    }
}