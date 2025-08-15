using UnityEngine;

public class Gem : MonoBehaviour
{
    public float xpValue;
    public float gemXpValue = 5f;
    //[SerializeField] private AudioSource gemCollectSound;
    //[SerializeField] private AudioSource levelUpSound;
    private PlayerLevelManager _playerLevelManager;
    private PlayerLevel _playerLevel;
    private PlayerManager _playerManager;

    public void Awake()
    {
        _playerLevel = FindObjectOfType<PlayerLevel>();
    }
    
    public void Setup(Color color, float scale, float xp)
    {
        GetComponent<Renderer>().material.color = color;
        transform.localScale = Vector3.one  * scale;
        gemXpValue = xp;
    }
}
