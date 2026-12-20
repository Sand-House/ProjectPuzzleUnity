using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemManager : Singleton<ItemManager>
{
    [SerializeField] private float sandGlassDuration = 3f;
    private void Start()
    {
        //세이브데이터에 접근하여 남은 아이템 로드
    }

    private void CheckItemIsRemain(int itemKey)
    {
        //itemKey에 해당하는 아이템의 남은 개수를 확인
        //아이템이 남아있다면 1개 차감
        //남아 있지 않다면 광고 로드
    }

    public void UseSandGlass()
    {
        int tempItemKey = 1;
        CheckItemIsRemain(tempItemKey);
        GameManager.Instance.PauseTimerAndRestart(sandGlassDuration);
    }

    public void UseBomb()
    {
        int tempItemKey = 2;
        CheckItemIsRemain(tempItemKey);
        ObjectSpawnManager.Instance.SpawnBomb();
    }

    public void UseUndo()
    {
        ObjectSlotManager objectSlotManagerInstance = ObjectSlotManager.Instance;
        
        int tempItemKey = 3;
        CheckItemIsRemain(tempItemKey);
        
        if (objectSlotManagerInstance.matchObjectList.Count == 0)
        {
            Debug.Log("Slot is empty");
            return;
        }

        List<MatchObject> matchObjectList = objectSlotManagerInstance.matchObjectList;
        int lastIndex = matchObjectList.Count - 1;
        matchObjectList[lastIndex].gameObject.SetActive(true);
        matchObjectList.RemoveAt(lastIndex);

        StartCoroutine(objectSlotManagerInstance.UpdateObjectSlot(false));
    }

    public void UseMagnet()
    {
        int tempItemKey = 4;
        CheckItemIsRemain(tempItemKey);

        int frequentObjectKey;
        int frequencyCount = 0;

        if (ObjectSlotManager.Instance.matchObjectList.Count == 0)
        {
            var foundMatchObjects = FindObjectsOfType<MatchObject>();
            var randomObject = foundMatchObjects[Random.Range(0, foundMatchObjects.Length)];
            frequentObjectKey = randomObject.objectData.objectKey;
        }

        else
        {
            (int, int) mostFrequentObject = ObjectSlotManager.Instance.GetMostFrequentObject();
            frequentObjectKey = mostFrequentObject.Item1;
            frequencyCount = mostFrequentObject.Item2;
        }
        
        ProcessAutoMatching(frequentObjectKey, frequencyCount);
    }

    private void ProcessAutoMatching(int frequentObjectKey, int frequencyCount)
    {
        ObjectSlotManager objectSlotManagerInstance = ObjectSlotManager.Instance;
        int remainingMatchObjectCount = objectSlotManagerInstance.objectNumToMatch - frequencyCount;

        if (objectSlotManagerInstance.matchObjectList.Count + remainingMatchObjectCount >
            objectSlotManagerInstance.maxObjectListCount)
        {
            Debug.Log("Can't progress");
            return;
        }
        
        var foundMatchObjects = FindObjectsOfType<MatchObject>();
        List<MatchObject> selectedObjectList = new();

        foreach (var elem in foundMatchObjects)
        {
            if (elem.objectData.objectKey == frequentObjectKey)
            {
                selectedObjectList.Add(elem);
            }
        }

        for (int i = 0; i < remainingMatchObjectCount; i++)
        {
            MatchObject randomSelectedObject = selectedObjectList[Random.Range(0, selectedObjectList.Count)];
            objectSlotManagerInstance.AppendMatchObject(randomSelectedObject);
            selectedObjectList.Remove(randomSelectedObject);
        }

        objectSlotManagerInstance.UpdateObjectSlot();
    }
}
