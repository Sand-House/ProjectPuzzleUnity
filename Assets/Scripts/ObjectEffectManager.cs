using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ObjectEffectManager : Singleton<ObjectEffectManager>
{
    [SerializeField] private Camera mainCamera;
    public float appendEffectDuration;
    [SerializeField] private float mergeEffectDuration;

    public void PlayObjectAppendEffect(MatchObject selectedObject, Image targetSlot)
    {
        Vector3 screenPosition = mainCamera.WorldToScreenPoint(selectedObject.gameObject.transform.position);
        GameObject imageObject = new GameObject();
        Image imageComponent = imageObject.AddComponent<Image>();
        imageComponent.sprite = selectedObject.objectData.objectSprite;
        imageObject.transform.SetParent(gameObject.transform, true);
        RectTransform rectTransform = imageObject.GetComponent<RectTransform>();
        rectTransform.position = screenPosition;
        rectTransform.sizeDelta = new Vector2(150, 150);

        Vector3 slotPosition = targetSlot.rectTransform.TransformPoint(Vector3.zero);

        StartCoroutine(MoveSprite(rectTransform, screenPosition, slotPosition, appendEffectDuration));
    }

    private IEnumerator MoveSprite(RectTransform imageRectTransform, Vector3 startPosition, Vector3 endPosition, float duration)
    {
        float elapsedTime = 0f;

        while (elapsedTime < duration)
        {
            imageRectTransform.position = Vector3.Lerp(startPosition, endPosition, elapsedTime / appendEffectDuration);
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        
        Destroy(imageRectTransform.gameObject);
    }

    private IEnumerator MoveSpriteMerge(List<RectTransform> imageRectTransformList)
    {
        float elapsedTime = 0f;
        float mergeReadyDuration = mergeEffectDuration * 0.6f;
        float mergeDelay = mergeEffectDuration * 0.1f;
        float mergeDuration = mergeEffectDuration * 0.3f;
        List<Vector3> startPositionList = new();
        List<Vector3> endPositionList = new();
        Vector3 mergePosition = new();
        
        for (int i = 0; i < imageRectTransformList.Count; i++)    
        {
            startPositionList.Add(imageRectTransformList[i].TransformPoint(Vector3.zero));
            endPositionList.Add(imageRectTransformList[i].TransformPoint(Vector3.zero) + Vector3.up * 150f);
            mergePosition += endPositionList[i];
        }

        mergePosition /= 3f;
        
        while (elapsedTime < mergeReadyDuration)
        {
            for (int i = 0; i < imageRectTransformList.Count; i++)
            {
                imageRectTransformList[i].position = Vector3.Lerp(startPositionList[i], endPositionList[i],
                    elapsedTime / mergeReadyDuration);
                elapsedTime += Time.deltaTime;
            }
            
            yield return null;
        }

        elapsedTime = 0;
        yield return new WaitForSeconds(mergeDelay);
        
        while (elapsedTime < mergeDuration)
        {
            for (int i = 0; i < imageRectTransformList.Count; i++)
            {
                imageRectTransformList[i].position = Vector3.Lerp(endPositionList[i], mergePosition, elapsedTime / mergeDuration);
                elapsedTime += Time.deltaTime;
            }
            
            yield return null;
        }

        foreach (var elem in imageRectTransformList)
        {
            Destroy(elem.gameObject);
        }
    }

    public void PlayObjectMergeEffect(List<Image> objectSlots, Sprite objectSprite)
    {
        List<RectTransform> imageRectTransformList = new();
        
        foreach (var elem in objectSlots)
        {
            GameObject imageObject = new GameObject();
            Image imageComponent = imageObject.AddComponent<Image>();
            imageComponent.sprite = objectSprite;
            imageObject.transform.SetParent(gameObject.transform, true);
            RectTransform rectTransform = imageObject.GetComponent<RectTransform>();
            imageRectTransformList.Add(rectTransform);
            rectTransform.position = elem.rectTransform.TransformPoint(Vector3.zero);
            rectTransform.sizeDelta = new Vector2(150, 150);
        }

        StartCoroutine(MoveSpriteMerge(imageRectTransformList));
    }
}
