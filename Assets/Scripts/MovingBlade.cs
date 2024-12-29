using UnityEngine;

public class MovingBlade : MovingObject
{
    [SerializeField] float rotationSpeed;

    void Update()
    {
        RotateBlade();
    }

    private void RotateBlade()
    {
        transform.Rotate(Vector3.forward, 30 * rotationSpeed * Time.deltaTime);
    }
}
