using UnityEngine;

public class Gem : MonoBehaviour
{
    [Header("****GemAttributes****")]
    public float gemXpValue = 5f;

    private PlayerLevel _playerLevel;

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
