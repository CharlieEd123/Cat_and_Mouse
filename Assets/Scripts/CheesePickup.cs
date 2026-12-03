using UnityEngine;

/// <summary>
/// Put this on each cheese object. The cheese needs a Collider with "Is Trigger" ticked.
/// When the mouse touches it: +1 point, a sound plays (optional), and the cheese disappears.
/// </summary>
[RequireComponent(typeof(Collider))]
public class CheesePickup : MonoBehaviour
{
    [Tooltip("Points this cheese is worth.")]
    [SerializeField] private int points = 1;

    [Tooltip("OPTIONAL. Sound played when the cheese is collected.")]
    [SerializeField] private AudioClip pickupSound;
    [SerializeField, Range(0f, 1f)] private float soundVolume = 1f;

    [Header("Look (optional)")]
    [SerializeField] private bool spin = true;
    [SerializeField] private float spinSpeed = 90f;
    [SerializeField] private bool bob = true;
    [SerializeField] private float bobHeight = 0.1f;
    [SerializeField] private float bobSpeed = 2f;

    private Vector3 startPos;
    private bool collected;

    private void Reset()
    {
        // Runs when the script is first added: make the collider a trigger automatically.
        GetComponent<Collider>().isTrigger = true;
    }

    private void Start()
    {
        startPos = transform.position;
    }

    private void Update()
    {
        if (spin) transform.Rotate(0f, spinSpeed * Time.deltaTime, 0f, Space.World);
        if (bob)
            transform.position = startPos + Vector3.up * (Mathf.Sin(Time.time * bobSpeed) * bobHeight);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (collected) return;

        // Only the mouse collects cheese (not the cat). We check for the mouse's movement script.
        if (other.GetComponentInParent<PlayerMovementInput>() == null) return;

        collected = true;

        if (ScoreManager.Instance != null) ScoreManager.Instance.AddPoint(points);
        if (pickupSound != null) AudioSource.PlayClipAtPoint(pickupSound, transform.position, soundVolume);

        Destroy(gameObject);
    }
}
