using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class ObjectDataDictionary : SerializableDictionary<int, ObjectData>{}

public class ObjectSpawnManager : Singleton<ObjectSpawnManager>
{
    [SerializeField] private GameObject matchObjectPrefab;
    [SerializeField] private GameObject bombPrefab;
    [SerializeField] private ObjectDataDictionary objectDataDictionary = new();
    [SerializeField] private float MixForce = 5000f;
    [SerializeField] private Vector3 defaultVector = new Vector3(0f, 12f, 0f);
    public ObjectDataDictionary ObjectDataDictProperty => objectDataDictionary;
    
    public void SpawnObject(int objectKey, Vector3 spawnPosition = default)
    {
        if (spawnPosition == default)
        {
            spawnPosition = defaultVector;
        }
            
        GameObject matchObjectInstance = Instantiate(matchObjectPrefab, spawnPosition, Quaternion.identity);
        matchObjectInstance.GetComponent<MatchObject>().Init(objectDataDictionary[objectKey]);
        Vector3 randomDirection = new Vector3(Random.Range(-1.0f, 1.0f), Random.Range(-1.0f, 1.0f), Random.Range(-1.0f, 1.0f)).normalized;
        matchObjectInstance.GetComponent<Rigidbody>().AddForce(randomDirection * MixForce);
    }

    public void SpawnBomb()
    {
        Instantiate(bombPrefab, defaultVector, Quaternion.identity);
    }
}
