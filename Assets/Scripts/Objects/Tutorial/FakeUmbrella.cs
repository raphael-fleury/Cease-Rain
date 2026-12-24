using UnityEngine;

public class FakeUmbrella : MonoBehaviour
{
    [SerializeField] GameObject prefab;
    [SerializeField] GameObject dialog;

    Marjory marjory;
    Rigidbody2D rb;
    Umbrella umbrella;

    void OnEnable()
    {
        Debug.Log("FakeUmbrella enabled");
        marjory = Marjory.instance;
        rb = GetComponent<Rigidbody2D>();
        umbrella = GetComponent<Umbrella>();

        if (!marjory || !rb || !umbrella)
        {
            Debug.LogError("FakeUmbrella requires Marjory, Rigidbody2D, and Umbrella components.", this);
            enabled = false;
            return;
        }

        transform.SetPositionX(marjory.transform.position.x);
        rb.constraints |= RigidbodyConstraints2D.FreezeRotation;
        rb.angularVelocity = 0f;
        umbrella.SetTarget(marjory.transform);
        umbrella.enabled = false;
    }

    void Update() => marjory.controllable = false;

    void OnTriggerEnter2D(Collider2D collider)
    {
        if (!collider.CompareTag("Player"))
            return;

        if (!dialog || !dialog.activeSelf)
            marjory.controllable = true;

        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
        // Keep the trigger active so MarjoryDefense can detect the umbrella.
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0f;
        umbrella.enabled = true;
        enabled = false;
    }
}
