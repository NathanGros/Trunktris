using UnityEngine;

public class Piece : MonoBehaviour
{
    public int spawnX;
    public int spawnY;
    public int x;
    public int y;
    public PieceType type;

    public (int x, int y)[] GetShape()
    {
        return type switch
        {
            PieceType.O => new[] { (0, 0), (1, 0), (0, 1), (1, 1) },
            PieceType.I => new[] { (0, 0), (1, 0), (2, 0), (3, 0) },
            PieceType.T => new[] { (0, 0), (1, 0), (2, 0), (1, 1) },
            PieceType.L => new[] { (0, 0), (1, 0), (2, 0), (2, 1) },
            PieceType.J => new[] { (0, 0), (1, 0), (2, 0), (0, 1) },
            PieceType.S => new[] { (0, 0), (1, 0), (1, 1), (2, 1) },
            PieceType.Z => new[] { (1, 0), (2, 0), (0, 1), (1, 1) },
            _ => new[] { (0, 0) }
        };
    }

    private bool CanMoveLeft(Grid grid)
    {
        (int x, int y)[] shape = GetShape();
        for (int i = 0; i < shape.Length; i++)
        {
            int cellX = x + shape[i].x - 1;
            int cellY = y + shape[i].y;
            if  (cellX < 0)
                return false;
            if (grid.IsFilled(cellX, cellY))
                return false;
        }
        return true;
    }
    
    public void MoveLeft(Grid grid)
    {
        if (!CanMoveLeft(grid))
            return;
        transform.position += Vector3.left;
        x -= 1;
    }

    private bool CanMoveRight(Grid grid)
    {
        (int x, int y)[] shape = GetShape();
        for (int i = 0; i < shape.Length; i++)
        {
            int cellX = x + shape[i].x + 1;
            int cellY = y + shape[i].y;
            if  (cellX >= grid.width)
                return false;
            if (grid.IsFilled(cellX, cellY))
                return false;
        }
        return true;
    }
    
    public void MoveRight(Grid grid)
    {
        if (!CanMoveRight(grid))
            return;
        transform.position += Vector3.right;
        x += 1;
    }

    public void Fall()
    {
        transform.position += Vector3.down;
        y -= 1;
    }

    public bool CanFall(Grid grid)
    {
        (int x, int y)[] shape = GetShape();
        for (int i = 0; i < shape.Length; i++)
        {
            int cellX = x + shape[i].x;
            int cellY = y + shape[i].y - 1;
            if  (cellY < 0)
                return false;
            if (grid.IsFilled(cellX, cellY))
                return false;
        }
        return true;
    }
}