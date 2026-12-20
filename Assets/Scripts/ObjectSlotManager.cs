using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ObjectSlotManager : Singleton<ObjectSlotManager>
{
    public List<MatchObject> matchObjectList = new();
    [SerializeField] private List<Image> objectSlotList = new();
    public int objectNumToMatch = 3;
    public int maxObjectListCount = 7;
    
    public void AppendMatchObject(MatchObject selectedObject)
    {
        selectedObject.gameObject.SetActive(false);
        matchObjectList.Add(selectedObject);
        ObjectEffectManager.Instance.PlayObjectAppendEffect(selectedObject, objectSlotList[matchObjectList.Count - 1]);
        CheckObjectsAreMatched(selectedObject);
    }
    
    private void CheckObjectsAreMatched(MatchObject selectedObject)
    {
        List<MatchObject> objectToRemove = new();
        List<Image> matchedSlots = new();
        bool isMerged = false;

        for (int i = 0; i < matchObjectList.Count; i++)
        {
            if (matchObjectList[i].objectData.objectKey == selectedObject.objectData.objectKey)
            {
                objectToRemove.Add(matchObjectList[i]);
                matchedSlots.Add(objectSlotList[i]);
            }
        }

        if (objectToRemove.Count >= objectNumToMatch)
        {
            isMerged = true;
            matchObjectList.RemoveAll(x => x.objectData.objectKey == selectedObject.objectData.objectKey);
            ObjectEffectManager.Instance.PlayObjectMergeEffect(matchedSlots, selectedObject.objectData.objectSprite);
            foreach (var elem in objectToRemove)
            {
                Destroy(elem.gameObject);
            }
        }
        
        StartCoroutine(UpdateObjectSlot(!isMerged));
    }

    public IEnumerator UpdateObjectSlot(bool isDelay = false)
    {
        if (isDelay)
        {
            yield return new WaitForSeconds(ObjectEffectManager.Instance.appendEffectDuration);
        }
        
        foreach (var objectSlot in objectSlotList)
        {
            objectSlot.sprite = null;
            Color color = objectSlot.color;
            color.a = 0;
            objectSlot.color = color;
        }

        for (int i = 0; i < matchObjectList.Count; i++)
        {
            objectSlotList[i].sprite = matchObjectList[i].objectData.objectSprite;
            Color color = objectSlotList[i].color;
            color.a = 1;
            objectSlotList[i].color = color;
        }
    }

    public (int, int) GetMostFrequentObject()
    {
        Dictionary<int, int> objectCountDictionary = new();
        (int, int) mostFrequentPair = (0, 0);

        foreach (var elem in matchObjectList)
        {
            int objectKey = elem.objectData.objectKey;
            if (objectCountDictionary.ContainsKey(objectKey))
            {
                objectCountDictionary[objectKey]++;
            }

            else
            {
                objectCountDictionary.Add(objectKey, 1);
            }
        }

        int maxCount = 0;

        foreach (var pair in objectCountDictionary)
        {
            if (pair.Value > maxCount)
            {
                mostFrequentPair = (pair.Key, pair.Value);
                maxCount = pair.Value;
            }
        }
        
        return mostFrequentPair;
    }
}
