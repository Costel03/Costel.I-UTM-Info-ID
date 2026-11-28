using UnityEngine;

public class CoinVisual : MonoBehaviour
{
    [SerializeField] private float bobHeight = 0.08f;
    [SerializeField] private float bobSpeed = 2.5f;
    [SerializeField] private float spinSpeed = 2f;

    private Vector3 startPosition;
    private float phase;

    private void Start()
    {
        startPosition = transform.localPosition;
        phase = Random.Range(0f, Mathf.PI * 2f);
    }

    private void Update()
    {
        float time = Time.time * bobSpeed + phase;
        transform.localPosition = startPosition + Vector3.up * (Mathf.Sin(time) * bobHeight);
        float width = Mathf.Abs(Mathf.Cos(Time.time * spinSpeed + phase)) * 0.7f + 0.3f;
        transform.localScale = new Vector3(width, 1f, 1f);
        transform.Rotate(0f, 0f, 18f * Time.deltaTime);
    }
}
