using UnityEngine;

public class Piece : MonoBehaviour
{
    public int spawnX;
    public int spawnY;
    public int x;
    public int y;
    public PieceType type;
    private (int x, int y)[] _shape;

    public (int x, int y)[] GetShape()
    {
        return _shape;
    }

    public bool IsPositionIllegal(Grid grid)
    {
        for (int i = 0; i < _shape.Length; i++)
        {
            int cellX = x + _shape[i].x;
            int cellY = y + _shape[i].y;
            if  (cellX < 0 || cellY < 0 || cellX >= grid.width || cellY >= grid.height)
                return true;
            if (grid.IsFilled(cellX, cellY))
                return true;
        }
        return false;
    }

    public void setType(PieceType newType)
    {
        type = newType;
        _shape = type switch
        {
            PieceType.O => new[] { (0, 0), (1, 0), (0, 1), (1, 1) },
            PieceType.I => new[] { (-1, 0), (0, 0), (1, 0), (2, 0) },
            PieceType.T => new[] { (-1, 0), (0, 0), (1, 0), (0, 1) },
            PieceType.L => new[] { (-1, 0), (0, 0), (1, 0), (1, 1) },
            PieceType.J => new[] { (-1, 0), (0, 0), (1, 0), (-1, 1) },
            PieceType.S => new[] { (-1, 0), (0, 0), (0, 1), (1, 1) },
            PieceType.Z => new[] { (0, 0), (1, 0), (-1, 1), (0, 1) },
            _ => new[] { (0, 0) }
        };
    }

    public void RotateClockwise(Grid grid)
    {
        if (type == PieceType.O)
            return;
        (int x, int y)[] newShape = new (int x, int y)[_shape.Length];
        for (int i = 0; i < _shape.Length; i++)
        {
            int cellX = _shape[i].x;
            int cellY = _shape[i].y;
            int newCellX = cellY;
            int newCellY = -cellX;
            newShape[i] = (newCellX, newCellY);
        }

        // Normal rotate
        bool canRotate = true;
        for (int i = 0; i < newShape.Length; i++)
        {
            int cellX = x + newShape[i].x;
            int cellY = y + newShape[i].y;
            if (cellX < 0 || cellY < 0 || cellX >= grid.width || cellY >= grid.height)
            {
                canRotate = false;
                break;
            }
            if (grid.IsFilled(cellX, cellY))
            {
                canRotate = false;
                break;
            }
        }
        if (canRotate)
        {
            transform.Rotate(0, 0, -90);
            _shape = newShape;
            return;
        }
        
        // Left wall kick
        canRotate = true;
        for (int i = 0; i < newShape.Length; i++)
        {
            int cellX = x + newShape[i].x + 1;
            int cellY = y + newShape[i].y;
            if (cellX < 0 || cellY < 0 || cellX >= grid.width || cellY >= grid.height)
            {
                canRotate = false;
                break;
            }
            if (grid.IsFilled(cellX, cellY))
            {
                canRotate = false;
                break;
            }
        }
        if (canRotate)
        {
            transform.Rotate(0, 0, -90);
            transform.position += Vector3.right;
            _shape = newShape;
            x++;
            return;
        }
        
        // Right wall kick
        canRotate = true;
        for (int i = 0; i < newShape.Length; i++)
        {
            int cellX = x + newShape[i].x - 1;
            int cellY = y + newShape[i].y;
            if (cellX < 0 || cellY < 0 || cellX >= grid.width || cellY >= grid.height)
            {
                canRotate = false;
                break;
            }
            if (grid.IsFilled(cellX, cellY))
            {
                canRotate = false;
                break;
            }
        }
        if (canRotate)
        {
            transform.Rotate(0, 0, -90);
            transform.position += Vector3.left;
            _shape = newShape;
            x--;
        }
    }

    private bool CanMoveLeft(Grid grid)
    {
        for (int i = 0; i < _shape.Length; i++)
        {
            int cellX = x + _shape[i].x - 1;
            int cellY = y + _shape[i].y;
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
        for (int i = 0; i < _shape.Length; i++)
        {
            int cellX = x + _shape[i].x + 1;
            int cellY = y + _shape[i].y;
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
        for (int i = 0; i < _shape.Length; i++)
        {
            int cellX = x + _shape[i].x;
            int cellY = y + _shape[i].y - 1;
            if  (cellY < 0)
                return false;
            if (grid.IsFilled(cellX, cellY))
                return false;
        }
        return true;
    }
}