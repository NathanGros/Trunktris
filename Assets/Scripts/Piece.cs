using UnityEngine;

public class Piece : MonoBehaviour
{
    public int x;
    public int y;
    public readonly (int x, int y)[] shape = { (0, 0), (1, 0), (0, 1), (1, 1) };

    private bool CanMoveLeft(Grid grid)
    {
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