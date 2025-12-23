using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class Portal : MonoBehaviour
{
    [Header("Main")]
    public Portal linkedPortal;
    public MeshRenderer screen;
    public int recursionLimit = 5;

    [Header("Clipping")]
    public float nearClipOffset = 0.05f;
    public float nearClipLimit = 0.2f;

    Camera playerCam;
    Camera portalCam;
    RenderTexture viewTexture;

    List<PortalTraveller> trackedTravellers = new();
    MeshFilter screenMeshFilter;

    void Awake()
    {
        playerCam = Camera.main;
        portalCam = GetComponentInChildren<Camera>();
        portalCam.enabled = false;
        screenMeshFilter = screen.GetComponent<MeshFilter>();
    }

    void OnEnable()
    {
        RenderPipelineManager.beginCameraRendering += OnBeginCameraRendering;
    }

    void OnDisable()
    {
        RenderPipelineManager.beginCameraRendering -= OnBeginCameraRendering;
    }

    void LateUpdate()
    {
        HandleTravellers();

        foreach (var t in trackedTravellers)
            t.hasTeleportedThisFrame = false;
    }

    void OnBeginCameraRendering(ScriptableRenderContext context, Camera cam)
    {
        if (cam != playerCam || !linkedPortal) return;

        PrePortalRender();
        RenderPortal(context);
        PostPortalRender();
    }

    void RenderPortal(ScriptableRenderContext context)
    {
        if (!CameraUtility.VisibleFromCamera(linkedPortal.screen, playerCam))
            return;

        CreateViewTexture();

        portalCam.projectionMatrix = playerCam.projectionMatrix;

        var renderPositions = new Vector3[recursionLimit];
        var renderRotations = new Quaternion[recursionLimit];

        Matrix4x4 localToWorld = playerCam.transform.localToWorldMatrix;
        int startIndex = 0;

        for (int i = 0; i < recursionLimit; i++)
        {
            localToWorld =
                transform.localToWorldMatrix *
                linkedPortal.transform.worldToLocalMatrix *
                localToWorld;

            int idx = recursionLimit - i - 1;
            renderPositions[idx] = localToWorld.GetColumn(3);
            renderRotations[idx] = localToWorld.rotation;

            portalCam.transform.SetPositionAndRotation(renderPositions[idx], renderRotations[idx]);
            startIndex = idx;
        }

        screen.shadowCastingMode = ShadowCastingMode.ShadowsOnly;

        for (int i = startIndex; i < recursionLimit; i++)
        {
            portalCam.transform.SetPositionAndRotation(renderPositions[i], renderRotations[i]);
            SetNearClipPlane();
            RenderCamera(context);
        }

        screen.shadowCastingMode = ShadowCastingMode.On;
    }

    void RenderCamera(ScriptableRenderContext context)
    {
        UniversalRenderPipeline.RenderSingleCamera(context, portalCam);
    }

    void HandleTravellers()
    {
        for (int i = 0; i < trackedTravellers.Count; i++)
        {
            var t = trackedTravellers[i];
            if (t.hasTeleportedThisFrame) continue;

            Transform tr = t.transform;
            Vector3 offset = tr.position - transform.position;

            float side = Mathf.Sign(Vector3.Dot(offset, transform.forward));
            float oldSide = Mathf.Sign(Vector3.Dot(t.previousOffsetFromPortal, transform.forward));

            if (side != oldSide)
            {
                Matrix4x4 m =
                    linkedPortal.transform.localToWorldMatrix *
                    transform.worldToLocalMatrix *
                    tr.localToWorldMatrix;

                Vector3 oldPos = tr.position;
                Quaternion oldRot = tr.rotation;

                t.Teleport(transform, linkedPortal.transform, m.GetColumn(3), m.rotation);
                t.graphicsClone.transform.SetPositionAndRotation(oldPos, oldRot);

                t.hasTeleportedThisFrame = true;
                trackedTravellers.RemoveAt(i);
                linkedPortal.OnTravellerEnterPortal(t);
                i--;
            }
            else
            {
                Matrix4x4 m =
                    linkedPortal.transform.localToWorldMatrix *
                    transform.worldToLocalMatrix *
                    tr.localToWorldMatrix;

                t.graphicsClone.transform.SetPositionAndRotation(m.GetColumn(3), m.rotation);
                t.previousOffsetFromPortal = offset;
            }
        }
    }

    void UpdateSliceParams(PortalTraveller t)
    {
        float side = SideOfPortal(t.transform.position);

        Vector3 portalToTraveller = t.transform.position - transform.position;

        // Project distance onto portal normal
        float offset = Vector3.Dot(portalToTraveller, transform.forward);

        // Original
        t.SetSliceParams(
            transform.position,
            transform.forward * side,
            offset,
            false
        );

        // Clone
        t.SetSliceParams(
            linkedPortal.transform.position,
            linkedPortal.transform.forward * -side,
            offset,
            true
        );
    }


    public void PrePortalRender()
    {
        foreach (var t in trackedTravellers)
            UpdateSliceParams(t);
    }

    public void PostPortalRender()
    {
        foreach (var t in trackedTravellers)
        {
            t.SetSliceParams(
                                transform.position,
                                transform.forward,
                                -100,
                            false
 );

            t.SetSliceParams(
    transform.position,
    transform.forward,
    -100,
    false
);

        }
    }

    void SetNearClipPlane()
    {
        Transform clipPlane = transform;
        float dot = Mathf.Sign(Vector3.Dot(clipPlane.forward, transform.position - portalCam.transform.position));

        Vector3 camPos = portalCam.worldToCameraMatrix.MultiplyPoint(clipPlane.position);
        Vector3 camNormal = portalCam.worldToCameraMatrix.MultiplyVector(clipPlane.forward) * dot;

        float dst = -Vector3.Dot(camPos, camNormal) + nearClipOffset;

        if (Mathf.Abs(dst) > nearClipLimit)
        {
            Vector4 plane = new Vector4(camNormal.x, camNormal.y, camNormal.z, dst);
            portalCam.projectionMatrix = playerCam.CalculateObliqueMatrix(plane);
        }
        else
        {
            portalCam.projectionMatrix = playerCam.projectionMatrix;
        }
    }

    void CreateViewTexture()
    {
        if (viewTexture && viewTexture.width == Screen.width && viewTexture.height == Screen.height)
            return;

        if (viewTexture) viewTexture.Release();

        viewTexture = new RenderTexture(Screen.width, Screen.height, 24);
        portalCam.targetTexture = viewTexture;
        linkedPortal.screen.material.SetTexture("_BaseMap", viewTexture);
    }

    public void OnTravellerEnterPortal(PortalTraveller t)
    {
        if (trackedTravellers.Contains(t)) return;

        t.EnterPortalThreshold();
        t.previousOffsetFromPortal = t.transform.position - transform.position;
        trackedTravellers.Add(t);
    }

    void OnTriggerEnter(Collider other)
    {
        var t = other.GetComponent<PortalTraveller>();
        if (t) OnTravellerEnterPortal(t);
    }

    void OnTriggerExit(Collider other)
    {
        var t = other.GetComponent<PortalTraveller>();
        if (t && trackedTravellers.Contains(t))
        {
            t.ExitPortalThreshold();
            trackedTravellers.Remove(t);
        }
    }

    float SideOfPortal(Vector3 pos)
    {
        return Mathf.Sign(Vector3.Dot(pos - transform.position, transform.forward));
    }
}
