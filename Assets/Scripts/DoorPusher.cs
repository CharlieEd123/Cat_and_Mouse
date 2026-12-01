using UnityEngine;

/// <summary>
/// Lets a CharacterController push doors. Only pushes Rigidbodies that have a SwingingDoor.
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class DoorPusher : MonoBehaviour
{
    [Tooltip("How hard the mouse pushes. Raise it if the door barely moves.")]
    [SerializeField] private float pushForce = 30f;
    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        Rigidbody rb = hit.collider.attachedRigidbody;
        if (rb == null || rb.isKinematic) return;

        SwingingDoor door = rb.GetComponent<SwingingDoor>();
        if (door == null) return;                              // only doors
        if (hit.moveDirection.y < -0.3f) return;               // ignore stepping on it

        Vector3 dir = hit.moveDirection;
        dir.y = 0f;
        if (dir.sqrMagnitude < 0.0001f) return;

        door.Unlatch();                                        // release the latch first
        rb.AddForceAtPosition(dir.normalized * pushForce, hit.point, ForceMode.Force);
    }
    
}
