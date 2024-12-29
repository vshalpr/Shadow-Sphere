using Unity.VisualScripting;
using UnityEngine;

public class DestructibleBox : MonoBehaviour
{
    [SerializeField] private GameObject destructibleBox;
    private const float FORCE_MAGNITUDE = 0.5f;
    private const float FORCE_MULTIPLIER = 0.6f;

    private Rigidbody2D[] childrenRigidbodies;

    private const string BLADE = "Blade";

    private void OnTriggerEnter2D(Collider2D collider)
    {
        if (collider.gameObject.CompareTag(BLADE))
        {
            GameObject newDestructibleBox = Instantiate(destructibleBox, transform.position, transform.rotation);
            ApplyForce(newDestructibleBox);
            Destroy(gameObject);
        }
    }

    private void ApplyForce(GameObject newDestructivleForce)
    {
        childrenRigidbodies = newDestructivleForce.GetComponentsInChildren<Rigidbody2D>();
        foreach (Rigidbody2D childRigidbody in childrenRigidbodies)
        {
            Vector2 forceDirection = Random.insideUnitCircle.normalized;
            Vector2 biasedDirection = forceDirection + (Vector2.up * FORCE_MULTIPLIER);
            childRigidbody.AddForce(biasedDirection * FORCE_MAGNITUDE, ForceMode2D.Impulse);
        }
    }
}
