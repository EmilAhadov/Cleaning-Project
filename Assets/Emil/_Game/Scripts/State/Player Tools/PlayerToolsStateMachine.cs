using Unity.VisualScripting;
using UnityEngine;

public class PlayerToolsStateMachine : StateMachine
{
    public Camera fpsCamera;
    public LayerMask cleanableLayer;
    public LayerMask wallLayer;
    public LayerMask grounLayer;

    

    

    [Header("Grab Object Settings")]
    public float lerpSpeed = 10f;
    public float objectRadius = 0.3f;
    public Transform grabPosition;

    [Header("Companion Settings")]
    public Transform companionTarget;
    public GameObject targetHover;


    private float _footprintTimer;

    [HideInInspector]
    public static PlayerToolsStateMachine Instance;
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }


       
    }


    private void Start()
    {
        SwitchState(new UsingHandsState(this));
    }

    void LateUpdate()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            Debug.Log("Hand State");
            SwitchState(new UsingHandsState(this));
        }

        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            Debug.Log("Mop State");
            SwitchState(new UsingMopState(this));
        }

        if (Input.GetKeyDown(KeyCode.Alpha7))
        {
            Debug.Log("Companion Control State");
            SwitchState(new UsingCompanionState(this));
        }

        MakeDirtyFootprint();
    }


    public GameObject SetRaycast(float distance, LayerMask targetLayer)
    {
        Ray ray = fpsCamera.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;


        if (Physics.Raycast(ray, out hit, distance, targetLayer))
        {
            return hit.collider.gameObject;
        }

        return null;
    }

    public GameObject SetRaycast(float distance)
    {
        Ray ray = fpsCamera.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;


        if (Physics.Raycast(ray, out hit, distance))
        {
            return hit.collider.gameObject;
        }

        return null;
    }

    public Vector3 SetRaycastForGround(float distance)
    {
        Ray ray = fpsCamera.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;


        if (Physics.Raycast(ray, out hit, distance, grounLayer))
        {
            return hit.point;
        }

        return Vector3.zero;
    }

    public void MakeDirtyFootprint()
    {
        Ray ray = new Ray(transform.position, Vector3.down);
        RaycastHit hit;


        if (Physics.Raycast(ray, out hit, 3f, cleanableLayer))
        {
            // Debug.Log("Work");
            if (hit.collider.CompareTag("Blood") && _footprintTimer == 0)
            {
                Debug.Log("Work");

                GameObject obj = GameAssets.Instance.bloodPool.GetPooledObject(1, transform.position, Quaternion.identity);

                _footprintTimer += 1;
            }
        }
        else
        {
            _footprintTimer = 0;
        }


    }
}
