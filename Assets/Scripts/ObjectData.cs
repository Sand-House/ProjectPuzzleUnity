using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Scriptable/ObjectData", fileName = "ObjectData")]
public class ObjectData : ScriptableObject
{
    public int objectKey;
    public string objectName;
    public Sprite objectSprite;
    public float objectScale;
    public GameObject objectPrefab;
}
