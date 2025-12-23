using UnityEngine;
using UnityEngine.UIElements;

public class UsingHandsState : PlayerToolsBaseState
{
    private GrabableObject grabableObject;
    private Rigidbody rb; // Rigidbody of the grabbed object
    //private Transform _grabPosition; // The position the object should follow (e.g., player's hand)

    private float throwForce = 40000f;
    private float scrollRotateSpeed = 10f;
    private Quaternion targetRotation;
    private Quaternion _ogRotation;

    private bool _isObjectRotating;
    float scroll;
    public UsingHandsState(PlayerToolsStateMachine playerToolsStateMachine) : base(playerToolsStateMachine)
    {
    }

    public override void Enter()
    {
        //stateMachine.grabPosition.rotation = grabableObject.transform.rotation;
        //grabableObject.transform.parent = stateMachine.grabPosition;
        stateMachine.grabPosition.rotation = new Quaternion(0, 0, 0, 0); 
    }

    public override void Exit()
    {
        if (grabableObject != null)
        {
            grabableObject.transform.parent = null;
            Drop();
        }
    }

    public override void FixedTick(float fixedDeltaTime)
    {
        if (grabableObject != null)
        {
            MoveObject();

            if (Input.GetMouseButton(0))
            {
                ThrowObject();
            }
        }

    }

    public override void Tick(float deltaTime)
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (grabableObject == null)
            {
                GameObject obj = stateMachine.SetRaycast(10f);

                if (obj != null && obj.TryGetComponent(out grabableObject))
                {
                    Grab();
                }
            }
            else
            {
                Drop();
            }
        }

        if (Input.GetMouseButton(2))
        {
            _isObjectRotating = true;
        }
        else
        {

            _isObjectRotating = false;
        }
    }

    private void MoveObject()
    {
        Vector3 playerPos = stateMachine.transform.position;

        Vector3 targetPos = stateMachine.grabPosition.position;

        Vector3 direction = targetPos - playerPos;
        float distance = direction.magnitude;

        RaycastHit hit;
        Vector3 finalTargetPosition;

        if (Physics.Raycast(playerPos, direction.normalized, out hit, distance, stateMachine.wallLayer))
        {
            finalTargetPosition = hit.point + (hit.normal * stateMachine.objectRadius);

            Debug.DrawRay(playerPos, direction, Color.red, Time.fixedDeltaTime);
        }
        else
        {
            finalTargetPosition = targetPos;

            Debug.DrawRay(playerPos, direction, Color.green, Time.fixedDeltaTime);
        }

        Vector3 smoothedPosition = Vector3.Lerp(rb.position, finalTargetPosition, stateMachine.lerpSpeed * Time.fixedDeltaTime);

        rb.MovePosition(smoothedPosition);

        RotateObject();
    }


    public void Grab()
    {
        rb = grabableObject.gameObject.GetComponent<Rigidbody>();

        rb.useGravity = false;
        //rb.isKinematic = true;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        targetRotation = rb.rotation;
    }

    public void Drop()
    {
        stateMachine.grabPosition.rotation = _ogRotation;
        rb.useGravity = true;
        grabableObject = null;
        rb.isKinematic = false;
    }

    private void ThrowObject()
    {
        stateMachine.grabPosition.rotation = _ogRotation;

        rb.isKinematic = false;
        rb.useGravity = true;

        rb.AddForce(stateMachine.fpsCamera.transform.forward * throwForce * Time.fixedDeltaTime, ForceMode.Impulse);

        grabableObject = null;
    }

    private void RotateObject()
    {
        if (grabableObject == null) return;

        if (_isObjectRotating)
        {
            // Fare hareketlerini alıyoruz
            float mouseX = Input.GetAxis("Mouse X") * scrollRotateSpeed;
            float mouseY = Input.GetAxis("Mouse Y") * scrollRotateSpeed;

            targetRotation *= Quaternion.AngleAxis(-mouseX, Vector3.up);
      
            targetRotation *= Quaternion.AngleAxis(mouseY, rb.transform.right);

            Quaternion smoothedRotation = Quaternion.Lerp(
                stateMachine.grabPosition.rotation,
                targetRotation,
                stateMachine.lerpSpeed * Time.fixedDeltaTime
            );

            stateMachine.grabPosition.rotation = smoothedRotation;
            rb.MoveRotation(smoothedRotation);
        }
        else
        {
            Quaternion smoothedRotation = Quaternion.Lerp(rb.rotation, stateMachine.grabPosition.rotation, stateMachine.lerpSpeed * Time.fixedDeltaTime);

            rb.MoveRotation(smoothedRotation);
        }
    }
}