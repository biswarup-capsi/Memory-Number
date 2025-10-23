using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IDragHandler
{
    private GridLayoutGroup gridLayout;
    public void OnDrag(PointerEventData eventData)
    {
        eventData.pointerDrag.transform.position = Input.mousePosition;
    }

    public void OnPointerDown(PointerEventData eventData)
    {

    }

    public void OnPointerUp(PointerEventData eventData)
    {
        List<RaycastResult> results = new();
        EventSystem.current.RaycastAll(eventData, results);
        foreach (var result in results)
        {
            if (result.gameObject != eventData.selectedObject && eventData.selectedObject.gameObject.name.Contains(result.gameObject.name))
            {
                Debug.Log("Matched");
                GameManager.instance.IncrementCount();
                eventData.selectedObject.transform.SetParent(result.gameObject.transform);
                eventData.selectedObject.gameObject.transform.localPosition = Vector3.zero;
                eventData.selectedObject.GetComponent<PlayerController>().enabled = false;
            }
            else if (result.gameObject != eventData.selectedObject && !eventData.selectedObject.gameObject.name.Contains(result.gameObject.name))
            {
                gridLayout.enabled = false;
                eventData.selectedObject.transform.SetParent(eventData.selectedObject.transform.parent);
                gridLayout.enabled = true;
            }
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gridLayout = transform.parent.GetComponent<GridLayoutGroup>();
    }

    // Update is called once per frame
    void Update()
    {

    }
}
