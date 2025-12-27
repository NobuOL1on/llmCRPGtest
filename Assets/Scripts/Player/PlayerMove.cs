using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMove : MonoBehaviour
{
    public float speed = 5f;

    private Vector2 moveInput;
    private Rigidbody rb;

    private NpcInteract currentNpc;

    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    public void OnInteract(InputValue value)
    {
        if (!value.isPressed) return;

        if (currentNpc != null)
        {
            currentNpc.Talk();
        }
    }

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        Camera cam = Camera.main;
        if (cam == null) return;

        Vector3 camRight = cam.transform.right;
        Vector3 camForward = cam.transform.forward;
        camRight.y = 0f;
        camForward.y = 0f;

        if (camRight.sqrMagnitude < 0.0001f || camForward.sqrMagnitude < 0.0001f) return;

        camRight.Normalize();
        camForward.Normalize();

        Vector3 move = camRight * moveInput.x + camForward * moveInput.y;
        if (move.sqrMagnitude > 1f) move.Normalize();

        rb.MovePosition(rb.position + move * speed * Time.fixedDeltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        // collider 在子物体也能拿到
        var npc = other.GetComponentInParent<NpcInteract>();
        if (npc != null)
        {
            currentNpc = npc;
            currentNpc.playerInRange = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        var npc = other.GetComponentInParent<NpcInteract>();
        if (npc != null && currentNpc == npc)
        {
            currentNpc.playerInRange = false;
            currentNpc = null;
        }
    }
}
