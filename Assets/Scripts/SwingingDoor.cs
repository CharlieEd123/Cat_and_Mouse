using UnityEngine;

[RequireComponent(typeof(HingeJoint))]
[RequireComponent(typeof(Rigidbody))]
public class SwingingDoor : MonoBehaviour
{
    [Tooltip("How far the door can swing in EACH direction (degrees).")]
    [SerializeField] private float maxOpenAngle = 60f;

    [Tooltip("Resistance to movement. High values stop the door bouncing.")]
    [SerializeField] private float damping = 20f;

    [Tooltip("Gentle pull toward closed. Keep this low; the latch does the final close.")]
    [SerializeField] private float closeStrength = 2f;

    [Header("Latch")]
    [Tooltip("When the door is within this many degrees of closed, it locks shut.")]
    [SerializeField] private float latchAngle = 8f;
    [Tooltip("The door won't latch until this many seconds after the last push.")]
    [SerializeField] private float pushGraceTime = 0.4f;

    private HingeJoint hinge;
    private Rigidbody rb;
    private bool latched;
    private float lastPushTime = -10f;

    private void Awake()
    {
        hinge = GetComponent<HingeJoint>();
        rb = GetComponent<Rigidbody>();

        JointSpring spring = hinge.spring;
        spring.spring = closeStrength;
        spring.damper = damping;
        spring.targetPosition = 0f;
        hinge.spring = spring;
        hinge.useSpring = true;

        SetLimits(maxOpenAngle);   // start unlatched; the first FixedUpdate will latch it if it's closed
    }

    // Called by DoorPusher while the mouse is pushing.
    public void Unlatch()
    {
        lastPushTime = Time.time;
        if (!latched) return;

        latched = false;
        SetLimits(maxOpenAngle);
    }

    private void FixedUpdate()
    {
        if (latched) return;
        if (Time.time - lastPushTime < pushGraceTime) return;

        if (Mathf.Abs(hinge.angle) <= latchAngle)
        {
            latched = true;
            rb.angularVelocity = Vector3.zero;
            SetLimits(0f);          // limits of 0 to 0 hold the door shut
        }
    }

    private void SetLimits(float angle)
    {
        JointLimits limits = hinge.limits;
        limits.min = -angle;
        limits.max = angle;
        limits.bounciness = 0f;     // no rebound off the limits
        hinge.limits = limits;
        hinge.useLimits = true;
    }
}