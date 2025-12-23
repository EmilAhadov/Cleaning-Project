using System.Collections.Generic;
using UnityEngine;

public class PortalTraveller : MonoBehaviour
{
    public GameObject graphicsObject;
    public GameObject graphicsClone { get; set; }
    public Vector3 previousOffsetFromPortal { get; set; }
    public Material[] originalMaterials { get; set; }
    public Material[] cloneMaterials { get; set; }

    public bool hasTeleportedThisFrame;

    public virtual void Teleport(Transform fromPortal, Transform toPortal, Vector3 pos, Quaternion rot)
    {
        Debug.Log("Teleport");
        transform.position = pos;
        transform.rotation = rot;
    }

    public virtual void EnterPortalThreshold()
    {
        if (graphicsClone == null)
        {
            graphicsClone = Instantiate(graphicsObject);
            graphicsClone.transform.parent = graphicsObject.transform.parent;
            originalMaterials = GetMaterials(graphicsObject);
            cloneMaterials = GetMaterials(graphicsClone);
        }
        graphicsClone.SetActive(true);
    }

    public virtual void ExitPortalThreshold()
    {
        if (graphicsClone) graphicsClone.SetActive(false);
        SetSliceParams(Vector3.zero, Vector3.zero, -100, false);
    }

    public void SetSliceParams(Vector3 centre, Vector3 normal, float offset, bool clone)
    {
        GameObject targetObj = clone ? graphicsClone : graphicsObject;
        if (targetObj == null) return;

        var renderers = targetObj.GetComponentsInChildren<Renderer>();
        MaterialPropertyBlock block = new MaterialPropertyBlock();

        foreach (var r in renderers)
        {
            // Mevcut block değerlerini al, yeni değerleri üzerine yaz

            r.GetPropertyBlock(block);
            block.SetVector("_SliceCentre", centre);
            block.SetVector("_SliceNormal", normal);
            block.SetFloat("_SliceOffsetDst", offset);
            r.SetPropertyBlock(block);
        }
    }

    Material[] GetMaterials(GameObject g)
    {
        var renderers = g.GetComponentsInChildren<Renderer>();
        var matList = new List<Material>();
        foreach (var r in renderers)
        {
            foreach (var mat in r.materials) matList.Add(mat);
        }
        return matList.ToArray();
    }
}