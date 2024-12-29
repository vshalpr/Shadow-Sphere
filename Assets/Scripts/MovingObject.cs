using System.Collections;
using UnityEngine;

public class MovingObject : MonoBehaviour
{
  [SerializeField] private Transform startPosition;
  [SerializeField] private Transform endPosition;
  [SerializeField] private float speed;
  [SerializeField] private float stopDuration;

  protected Transform target;
  protected const float minDistance = 0.01f;
  private bool isMoving = true;

  private void Start()
  {
    target = endPosition;
    StartCoroutine(MoveRoutine());
  }

  private IEnumerator MoveRoutine()
  {
    while (true)
    {
      if (isMoving)
      {
        PerformMovement();

        if (Vector2.Distance(transform.position, target.position) < minDistance)
        {
          isMoving = false;

          yield return new WaitForSeconds(stopDuration);

          // Toggle the target
          target = target == startPosition ? endPosition : startPosition;
          isMoving = true;
        }
      }

      yield return null;
    }
  }

  protected virtual void PerformMovement()
  {
    transform.position = Vector2.MoveTowards(transform.position, target.position, speed * Time.deltaTime);
  }
}
