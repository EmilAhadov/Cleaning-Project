using UnityEngine;

public class GrabableObject : MonoBehaviour
{
    void OnCollisionEnter(Collision collision)
    {
        ContactPoint contact = collision.contacts[0];

        GameObject obj = GameAssets.Instance.bloodPool.GetPooledObject(0, contact.point + (contact.normal * 0.01f), Quaternion.FromToRotation(Vector3.up, contact.normal));

        obj.transform.Rotate(0, Random.Range(0, 360), 0);

        obj.transform.SetParent(collision.transform);
    }
}