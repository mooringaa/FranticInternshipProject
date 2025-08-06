using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerLevelManager : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI TextLevelUI;
    
    private int _currentLevel = 0;
    
    public int CurrentLevel
    {
        get{ return _currentLevel; }
        set
        {
            _currentLevel = value; 
            TextLevelUI.text = "Current Level: "+CurrentLevel.ToString();
            PlayerPrefs.GetInt("CurrentLevel", CurrentLevel);
        }
    }
    
    // Update is called once per frame
    void Update()
    {
        
    }
}
