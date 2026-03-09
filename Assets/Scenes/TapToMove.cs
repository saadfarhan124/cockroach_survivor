using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class RoachMovement : MonoBehaviour
{
    public float speed = 7f;
    public float turnSpeed = 12f;
    public FixedJoystick joystick;

    Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        rb.useGravity = false;
        rb.drag = 8f;                  // stops sliding
        rb.angularDrag = 999f;         // stops spin
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
        rb.interpolation = RigidbodyInterpolation.Interpolate;

        rb.constraints = RigidbodyConstraints.FreezeRotationX |
                         RigidbodyConstraints.FreezeRotationZ;
    }

    void FixedUpdate()
    {
        float h = joystick.Horizontal;
        float v = joystick.Vertical;

        Vector3 moveDir = new Vector3(h, 0f, v);

        if (moveDir.magnitude > 0.1f)
        {
            // Move (tight, no ice sliding)
            Vector3 targetVel = moveDir.normalized * speed;
            rb.velocity = new Vector3(targetVel.x, rb.velocity.y, targetVel.z);

            // Face movement direction
            Quaternion targetRot = Quaternion.LookRotation(moveDir);
            rb.MoveRotation(Quaternion.Slerp(rb.rotation, targetRot, turnSpeed * Time.fixedDeltaTime));
        }
        else
        {
            // Hard stop when no input
            rb.velocity = new Vector3(0f, rb.velocity.y, 0f);
        }
    }

    void OnCollisionStay(Collision col)
    {
        if (col.gameObject.CompareTag("NoSpawnZone"))
        {
            Vector3 away = transform.position - col.contacts[0].point;
            away.y = 0f;

            rb.velocity = Vector3.zero;
            rb.AddForce(away.normalized * 2f, ForceMode.VelocityChange);
        }
    }
}