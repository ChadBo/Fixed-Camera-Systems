
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public bool canMove = true;

    [Header("Orientation")]
    Transform cam;
    Vector3 camForward;

    public Transform orientation;
    public bool isReorienting;
    
    public float reorientDuration;
    private Vector2 onStartReorient_Facing;
    public AnimationCurve ReorientRotationCurve;

    Vector2 movement;
    Vector3 facing;
    public float rotateToMoveDirTime;

    private Rigidbody rb;

    [SerializeField] private Vector3 targetMove;
    [SerializeField] private Vector3 currentMove;

    [Header("Speed")]
    public float speed = 6f;
    public float sprintSpeed = 6f;
    public float walkSpeed = 3f;
    public float acceleration = 12f;
    public float deceleration = 16f;


    private void Start()
    {
        StartReorient();
        rb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        if (!canMove)
        {
            targetMove = Vector3.zero;
            return;
        }
        
        lastMovementInput = movement;
        movement = InputManager.movementInput;
        if(currentMove.magnitude > 0)
        {
            facing = currentMove;
            transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.LookRotation(facing),
                rotateToMoveDirTime*Time.deltaTime);
        }
        
        Reorient();

        targetMove = orientation.right * movement.x + orientation.forward * movement.y;

        targetMove = Vector3.ClampMagnitude(targetMove, 1f) * speed;
    }

    private void FixedUpdate()
    {
        float accel = targetMove.sqrMagnitude > 0.01f
            ? acceleration
            : deceleration;

        currentMove = Vector3.MoveTowards(
            currentMove,
            targetMove,
            accel * Time.fixedDeltaTime
        );

        Vector3 velocity = rb.linearVelocity;

        velocity.x = currentMove.x;
        velocity.z = currentMove.z;

        rb.linearVelocity = velocity;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("CamSwitchTrigger"))
        {
            FixedCameraManager.instance.SwitchCamera(other);
            StartReorient();
        }
    }

    public void StartReorient()
    {
        cam = FixedCameraManager.instance.currentCamera.transform;
        camForward = Vector3.ProjectOnPlane(cam.forward, Vector3.up).normalized;

        onStartReorient_Facing = lastMovementInput;
    }

    Vector2 lastMovementInput;
    public float skipReorientationInputDegreeMin;
    private void Reorient()
    {
        orientation.rotation = Quaternion.Lerp(orientation.rotation, Quaternion.LookRotation(camForward),
            reorientDuration * Time.deltaTime);

        isReorienting = Vector3.Angle(orientation.forward, camForward) > 0.1f;
        if(isReorienting)
        {
            if(Vector2.Angle(onStartReorient_Facing, InputManager.movementInput) > skipReorientationInputDegreeMin)
            {
                orientation.rotation = Quaternion.LookRotation(camForward);
            }
        }
    }
}
