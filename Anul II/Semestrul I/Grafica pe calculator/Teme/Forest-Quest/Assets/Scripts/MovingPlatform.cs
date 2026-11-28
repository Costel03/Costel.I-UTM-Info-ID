using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    [SerializeField] private Vector3 movement = new Vector3(3f, 0f, 0f);
    [SerializeField] private float speed = 1.5f;

    private Vector3 startPosition;
    private float phase;

    private void Start()
    {
        startPosition = transform.position;
        phase = Random.Range(0f, Mathf.PI * 2f);
    }

    private void Update()
    {
        float offset = (Mathf.Sin(Time.time * speed + phase) + 1f) * 0.5f;
        Vector3 position = Vector3.Lerp(startPosition, startPosition + movement, offset);
        transform.position = position;
    }
}
