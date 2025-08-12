using UnityEngine;

public class UIManager : MonoBehaviour
{
    public GameManager gameManager;

    private void Awake()
    {
        SubscribeEvents();
    }

    private void SubscribeEvents()
    {
        gameManager.GameplayFinished += OnGameplayFinished;
    }
    
    private void OnGameplayFinished(bool isSuccess)
    {
        if (isSuccess)
        {
            //TODO : Show success UI
        }
        else
        {
            //TODO : Show fail UI
        }
    }
}