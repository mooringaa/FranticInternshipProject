using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PlayerHealthManager : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI TextHealthUI; 
    private float _health;

    public float Health
    {
        get { return _health; }
        set
        {
            _health = value;
            TextHealthUI.text = "Health: "+ Health.ToString();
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
            PlayerPrefs.GetFloat("Health", Health);
        }
    }
}
