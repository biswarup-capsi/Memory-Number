using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [SerializeField]
    private List<GameObject> prefabs = new();
    [SerializeField]
    private List<GameObject> cards = new();

    private List<GameObject> slots = new();
    Button[] slotButtons;
    private int count = 0;
    public static GameManager instance;

    private void Awake()
    {
        instance = this;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        LoadSlots();
        InstantiateSlots();
        InstantiateCards();
        slotButtons = GetComponentsInChildren<Button>();

        StartCoroutine(Hidetext());
    }

    // Update is called once per frame
    void Update()
    {
        if (count == 4)
        {
            Debug.Log("you win!");
        }
    }

    #region Utility Methods
    void Shuffle()
    {
        for (int i = 0; i < prefabs.Count; i++)
        {
            GameObject temp = prefabs[i];
            int randomIndex = Random.Range(i, prefabs.Count);
            prefabs[i] = prefabs[randomIndex];
            prefabs[randomIndex] = temp;
        }
    }

    void LoadSlots()
    {
        Shuffle();
        int i = 1;
        foreach (var prefab in prefabs)
        {
            if (i > 4) break;
            slots.Add(prefab);
            i++;
        }
    }

    void InstantiateSlots()
    {
        foreach (var card in slots)
        {
            var text = card.GetComponentInChildren<TextMeshProUGUI>();
            if (text != null && string.IsNullOrEmpty(text.text))
                text.text = card.name;
            Instantiate(card, transform);

        }
    }

    void InstantiateCards()
    {
        foreach (var card in cards)
        {
            Instantiate(card, GameObject.Find("Panel").transform);
        }
    }

    public void ShowText()
    {
        ToggleText(true);
        StartCoroutine(Hidetext());
    }

    IEnumerator Hidetext()
    {
        yield return new WaitForSeconds(1.5f);
        ToggleText(false);
    }

    void ToggleText(bool toggle)
    {

        foreach (var slot in slotButtons)
        {
            var text = slot.GetComponentInChildren<TextMeshProUGUI>();
            text.gameObject.GetComponent<TMP_Text>().enabled = toggle;
        }
    }
    public void IncrementCount()
    {
        count++;
    }

    #endregion
}
