using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class GameManager : Singleton<GameManager>
{
    private List<Vector3> spawnPositionList = new();
    [SerializeField] private Timer timer;
    private bool isTimerPaused = false;
    [SerializeField] private float remainingTime;
    private StageData stageData = new ();

    private void Start()
    {
       for (float y = 12; y <= 20; y++)
       {
            for (float x = -2; x <= 2; x++)
            {
                for (float z = -3; z <= 3; z++)
                {
                    spawnPositionList.Add(new Vector3(x, y, z));
                }
            }
       }
       
       LoadStageData();
       ProcessStageData();
    }

    private void LoadStageData()
    {
        //Temp data
        stageData.numOfMatchObjectType = 6;
        stageData.numOfTotalObject = 48;
        stageData.numOfTargetObjectToMatch = new[] { 6, 9, 9 };
        stageData.timeLimit = 300f;
        stageData.rewardScore = 500;
    }

    private void ProcessStageData()
    {
        for (int i = 0; i < 9 ; i++)
        {
            ObjectSpawnManager.Instance.SpawnObject(100, spawnPositionList[i]);
            ObjectSpawnManager.Instance.SpawnObject(105, spawnPositionList[i]);
            ObjectSpawnManager.Instance.SpawnObject(110, spawnPositionList[i]);
            ObjectSpawnManager.Instance.SpawnObject(115, spawnPositionList[i]);
            ObjectSpawnManager.Instance.SpawnObject(120, spawnPositionList[i]);
            ObjectSpawnManager.Instance.SpawnObject(125, spawnPositionList[i]);
            ObjectSpawnManager.Instance.SpawnObject(130, spawnPositionList[i]);
        }
    }

    private void Update()
    {
        if (isTimerPaused) return;
        
        if (remainingTime > 0)
        {
            remainingTime -= Time.deltaTime;
        }

        else
        {
            remainingTime = 0;
        }
        
        timer.UpdateTimerUI(remainingTime);
    }

    public void PauseTimerAndRestart(float timeStopDuration)
    {
        if (isTimerPaused) return;
        isTimerPaused = true;
        StartCoroutine(RestartTimer(timeStopDuration));
    }

    private IEnumerator RestartTimer(float duration)
    {
        yield return new WaitForSeconds(duration);
        isTimerPaused = false;
    }
}