public class Grid
{
    public int width = 6;
    public int height = 12;
    bool[,] cells;

    public Grid()
    {
        cells = new bool[width, height];
    }

    public bool IsFilled(int x, int y)
    {
        return cells[x, y];
    }

    public void PlacePiece(Piece piece)
    {
        (int x, int y)[] shape = piece.GetShape();
        for (int i = 0; i < shape.Length; i++)
        {
            int cellX = piece.x + shape[i].x;
            int cellY = piece.y + shape[i].y;
            if  (cellX < 0 || cellX >= width || cellY < 0 || cellY >= height)
                continue;
            cells[cellX, cellY] = true;
        }
    }

    public void ResetGrid()
    {
        cells = new bool[width, height];
    }
}