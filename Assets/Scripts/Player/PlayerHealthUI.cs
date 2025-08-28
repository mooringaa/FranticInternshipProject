using System.Collections.Generic;
using UnityEngine;

public class PlayerHealthUI : MonoBehaviour
{
    [Header("****References****")]
    public HeartUIElement heartUIElementPrefab;
    public Transform heartContainer;

    [Header("****List***")]
    public List<HeartUIElement> heartUIElements;

    public void Initialize(int totalHealth)
    {
        for (int i = heartUIElements.Count - 1; i >= 0; i--)
        {
            var itemToDestroy = heartUIElements[i];
            Destroy(itemToDestroy.gameObject);
        }
        
        heartUIElements?.Clear();

        CreateHeartUIElements(totalHealth);
        
        UpdateHealthUI(totalHealth);
    }

    private void CreateHeartUIElements(int heartUIElementCount)
    {
        for (int i = 0; i < heartUIElementCount; i++)
        {
            var instantiatedHeart = Instantiate(heartUIElementPrefab, heartContainer);
            heartUIElements.Add(instantiatedHeart);
        }
    }

    public void UpdateHealthUI(int remainingPlayerHealth)
    {
        Debug.Log("Remaininng Health: " + remainingPlayerHealth);
        
        var totalCount = heartUIElements.Count;

        for (int i = 0; i < totalCount; i++)
        {
            if (i < remainingPlayerHealth)
            {
                heartUIElements[i].ChangeState(HeartState.Filled);
            }
            else
            {
                heartUIElements[i].ChangeState(HeartState.Empty);
            }
        }
    }
}