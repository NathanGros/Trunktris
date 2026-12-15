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
        for (int i = 0; i < piece.shape.Length; i++)
        {
            int cellX = piece.x + piece.shape[i].x;
            int cellY = piece.y + piece.shape[i].y;
            if  (cellX < 0 || cellX >= width || cellY < 0 || cellY >= height)
                continue;
            cells[cellX, cellY] = true;
        }
    }
}