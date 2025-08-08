using System.Collections;
using UnityEngine;
using UnityEngine.UI;


public class ChangeHearts : MonoBehaviour
{
    public Sprite emptyHeartImg;
    public Sprite fullHeartImg;
    
    public int imgTypeNumber;

    
    public void ChangeImages(int imgType)
    {
        switch (imgTypeNumber)
        {
            case 0:
                GetComponent<Image>().sprite = fullHeartImg;
                break;
            case 1:
                GetComponent<Image>().sprite = emptyHeartImg;
                break;
            default:
                Debug.Log("Error, hearts.");
                break;
        }
    }
}