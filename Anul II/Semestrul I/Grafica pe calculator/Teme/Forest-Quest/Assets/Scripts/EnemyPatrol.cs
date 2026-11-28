using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    [SerializeField] private float speed = 2f;
    [SerializeField] private float leftLimit = -1f;
    [SerializeField] private float rightLimit = 1f;
    [SerializeField] private bool startMovingRight = true;

    private float leftPosition;
    private float rightPosition;
    private bool movingRight;

    private void Start()
    {
        leftPosition = transform.position.x + leftLimit;
        rightPosition = transform.position.x + rightLimit;
        movingRight = startMovingRight;
    }

    private void Update()
    {
        float direction = movingRight ? 1f : -1f;
        transform.Translate(Vector3.right * direction * speed * Time.deltaTime);

        if (movingRight && transform.position.x >= rightPosition)
            movingRight = false;
        else if (!movingRight && transform.position.x <= leftPosition)
            movingRight = true;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.collider.CompareTag("Player"))
            return;

        Vector2 normal = collision.GetContact(0).normal;
        if (normal.y > 0.5f)
        {
            Destroy(gameObject);
            GameManager.Instance.AddCoin(2);
        }
        else
        {
            GameManager.Instance.PlayerHit();
        }
    }
}
