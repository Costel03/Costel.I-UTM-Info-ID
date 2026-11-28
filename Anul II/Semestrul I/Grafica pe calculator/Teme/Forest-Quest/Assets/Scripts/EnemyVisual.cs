using UnityEngine;

public class EnemyVisual : MonoBehaviour
{
    [SerializeField] private Transform[] legs;
    [SerializeField] private float legSwingSpeed = 9f;

    private Transform shell;
    private float phase;

    private void Start()
    {
        shell = transform.Find("Beetle Art/Shell");
        phase = Random.Range(0f, Mathf.PI * 2f);
    }

    private void Update()
    {
        float swing = Mathf.Sin(Time.time * legSwingSpeed + phase) * 18f;
        if (legs == null)
            return;

        for (int i = 0; i < legs.Length; i++)
            if (legs[i] != null)
                legs[i].localRotation = Quaternion.Euler(0f, 0f, (i % 2 == 0 ? swing : -swing));

        if (shell != null)
            shell.localPosition = new Vector3(0f, 0.035f + Mathf.Sin(Time.time * 5f + phase) * 0.025f, 0f);
    }

    public void SetLegs(Transform[] beetleLegs)
    {
        legs = beetleLegs;
    }
}
