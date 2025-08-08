using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerHealthManager : PlayerHealth
{
    [SerializeField] TextMeshProUGUI TextHealthUI;
    private float _health;

    
    public float Health
    {
        get
        {
            return _health;
        }
        set
        {
            _health = value;
            TextHealthUI.text = $"Health: {_health}" + Health.ToString();
            if (Health >= 70)
            {
                TextHealthUI.color = Color.green;
            }
            else if (Health < 70 && Health >= 40)
            {
                TextHealthUI.color = Color.yellow;
            }
            else
            {
                TextHealthUI.color = Color.red;
            }
            PlayerPrefs.SetFloat("Health", Health);
            PlayerPrefs.Save();
        }
    }

}
