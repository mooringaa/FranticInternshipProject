using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthUI : UIPage
{
    [Header("*PlayerHealthUI Attributes*")]
    public Slider healthSlider;
    public Transform player;
    public Vector3 offset = new Vector3(0, -2f, 0); // height offset above player

    [Header("*References*")]
    public Canvas uiCanvas;

    private Camera mainCamera; 
    private RectTransform _rectTransform;

    private void Awake()
    {
        _rectTransform = GetComponent<RectTransform>();

        if (!uiCanvas) 
            uiCanvas = GetComponentInParent<Canvas>();
    }

    private void LateUpdate()
    {
        if (player == null)
            return;

        if (mainCamera == null)
        {
            mainCamera = Camera.main; 
            if (mainCamera == null)
                return; // wait until camera exists
        }

        Vector3 screenPos = mainCamera.WorldToScreenPoint(player.position + offset);

        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                uiCanvas.transform as RectTransform,
                screenPos,
                uiCanvas.worldCamera, // UI camera
                out Vector2 localPoint
            ))
        {
            _rectTransform.localPosition = localPoint;
        }
    }

    public void Initialize(float maxHealth)
    {
        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = maxHealth;
        }
    }

    public void UpdateHealth(float currentHealth)
    {
        if (healthSlider != null)
            healthSlider.value = currentHealth;
    }

    protected override void OnShow()
    {
        
    }

    protected override void OnHide()
    {
        
    }
}