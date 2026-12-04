using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class HUD : MonoBehaviour
{
    [SerializeField] private Transform _checklistParent;
    [SerializeField] private ChecklistItemUI _checklistItemPrefab;
    // Add member variables for all of the Text you'll need to update.
    [SerializeField] private TMP_Text _timerText;
    [SerializeField] private TMP_Text _commonText;
    [SerializeField] private TMP_Text _uncommonText;
    [SerializeField] private TMP_Text _rareText;
    

    private List<ChecklistItemUI> _checklistItems;

    // ------------------------------------------------------------------------
    public void SetRequiredItems (List<GameObject> items)
    {
        _checklistItems = new List<ChecklistItemUI>();

        foreach (GameObject item in items)
         {
             ChecklistItemUI newItem = Instantiate(_checklistItemPrefab, _checklistParent);
             newItem.SetItem(item);
             _checklistItems.Add(newItem);
        }
        
    }

    // ------------------------------------------------------------------------
    public void KickedItem(GameObject item)
    {
        foreach (ChecklistItemUI checklistItem in _checklistItems)
         {
             if (checklistItem._requiredItem == item)
             {
                checklistItem.FoundItem();
             }
        }
    }

    // ------------------------------------------------------------------------
    public void UpdatePointsText (int commonPoints, int uncommonPoints, int rarePoints)
    {
        // Update all of the text.
        _commonText.text = "Common : " + commonPoints;
        _uncommonText.text = "Uncommon : " + (uncommonPoints * 2);
        _rareText.text = "Rare : " + (rarePoints * 3);
    }

    // ------------------------------------------------------------------------
    public void UpdateTimerText (float timeLeft)
    {
        _timerText.text = Mathf.CeilToInt(timeLeft).ToString();
    }
}