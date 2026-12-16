using UnityEngine;

public class MovingSound : MonoBehaviour
{
    public float speed = 10f;
    public float distance = 8f;

    private Vector3 startPosition;

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        float movement = Mathf.Sin(Time.time * speed / distance) * distance;

        transform.position = startPosition + Vector3.right * movement;
    }
}