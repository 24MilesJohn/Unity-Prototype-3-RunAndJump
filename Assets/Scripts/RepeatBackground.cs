using UnityEngine;

public class RepeatBackground : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private Vector3 startPos;
    private float offset;
    void Start()
    {
        startPos = transform.position;
        offset = GetComponent<BoxCollider>().size.x / 2;
    }

    // Update is called once per frame
    void Update()
    {
        if (transform.position.x < startPos.x - offset)
        {
            transform.position = startPos;
        }
    }
}
