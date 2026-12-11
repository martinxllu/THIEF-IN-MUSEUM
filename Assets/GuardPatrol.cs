using UnityEngine;

public class GuardPatrol : MonoBehaviour
{
    [SerializeField] private Vector2 pointA = new Vector2(-2f, 0f);
    [SerializeField] private Vector2 pointB = new Vector2(2f, 0f);
    [SerializeField] private float speed = 1.2f;
    [SerializeField] private float pauseSeconds = 0.6f;
    private bool movingToB = true;
    private float pauseRemaining;

    void Update()
    {
        if (GameManager.Instance == null || !GameManager.Instance.IsPlaying) return;
        if (pauseRemaining > 0f)
        {
            pauseRemaining -= Time.deltaTime;
            return;
        }

        Vector2 target = movingToB ? pointB : pointA;
        Vector2 direction = target - (Vector2)transform.position;
        if (direction.sqrMagnitude > 0.001f)
        {
            transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg);
            transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);
        }
        else
        {
            movingToB = !movingToB;
            pauseRemaining = pauseSeconds;
        }
    }
}
