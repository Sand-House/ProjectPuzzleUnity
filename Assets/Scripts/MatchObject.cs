using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MatchObject : MonoBehaviour
{
    public ObjectData objectData;
    [SerializeField] private MeshFilter meshFilter;
    [SerializeField] private MeshRenderer meshRenderer;

    public void Init(ObjectData data)
    {
        objectData = data;
        transform.localScale = Vector3.one * objectData.objectScale;
        meshFilter.mesh = objectData.objectPrefab.GetComponent<MeshFilter>().sharedMesh;
        meshRenderer.materials = objectData.objectPrefab.GetComponent<MeshRenderer>().sharedMaterials;
        Collider colliderData = objectData.objectPrefab.GetComponent<Collider>();
        Collider newCollider = gameObject.AddComponent(colliderData.GetType()) as Collider;

        switch (newCollider)
        {
            case BoxCollider _:
                BoxCollider newBoxCollider = (BoxCollider)newCollider;
                BoxCollider boxColliderData = (BoxCollider)colliderData;
                newBoxCollider.size = boxColliderData.size;
                newBoxCollider.center = boxColliderData.center;
                break;
            
            case CapsuleCollider _:
                CapsuleCollider newCapsuleCollider = (CapsuleCollider)newCollider;
                CapsuleCollider capsuleColliderData = (CapsuleCollider)colliderData;
                newCapsuleCollider.center = capsuleColliderData.center;
                newCapsuleCollider.radius = capsuleColliderData.radius;
                newCapsuleCollider.height = capsuleColliderData.height;
                newCapsuleCollider.direction = capsuleColliderData.direction;
                break;
            
            case SphereCollider _:
                SphereCollider newSphereCollider = (SphereCollider)newCollider;
                SphereCollider sphereColliderData = (SphereCollider)colliderData;
                newSphereCollider.center = sphereColliderData.center;
                newSphereCollider.radius = sphereColliderData.radius;
                break;
        }
    }
    
    private void OnMouseDown()
    {
        ObjectSlotManager.Instance.AppendMatchObject(this);
    }
}
