using UnityEngine;

public class Piece : MonoBehaviour
{
    public void MoveLeft()
    {
        if (transform.position.x <= 1)
            return;
        transform.position += Vector3.left;
    }

    public void MoveRight()
    {
        if (transform.position.x >= 5)
            return;
        transform.position += Vector3.right;
    }

    public void Fall()
    {
        transform.position += Vector3.down;
    }

    public bool CanFall()
    {
        return transform.position.y > 1;
    }
}