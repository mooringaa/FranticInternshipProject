using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PlayerHealthManager : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI textHealthUI; 
    private float _health;

    public float Health
    {
        get { return _health; }
        set
        {
            _health = value;
            textHealthUI.text = "Health: "+_health.ToString();
            if (_health >= 70)
            {
                textHealthUI.color = Color.green;
            }
            else if (_health < 70 && _health >= 40)
            {
                textHealthUI.color = Color.yellow;
            }
            else
            {
                textHealthUI.color = Color.red;
            }
            PlayerPrefs.GetFloat("Health", value);
        }
    }
}
