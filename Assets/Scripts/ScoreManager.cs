using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ScoreManager : MonoBehaviour
{
    // Start is called before the first frame update
    
    [SerializeField] TextMeshProUGUI TextScoreUI;

    private int _scr;
    
    public int Score
    {
        get { return _scr; }
        set
        {
            _scr = value; 
            TextScoreUI.text = "TOTAL KILLS: \n"+ Score.ToString();
            PlayerPrefs.GetInt("TOTAL KILLS\n", Score);
        }
    }
}
