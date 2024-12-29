using UnityEngine;

public class Collectible : MonoBehaviour
{
    void Update()
    {
        transform.Rotate((float)(0.5 + Time.deltaTime), (float)(0.5 + Time.deltaTime), (float)(0.5 + Time.deltaTime));
    }
}
