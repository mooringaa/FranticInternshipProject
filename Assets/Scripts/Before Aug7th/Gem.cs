using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Gem : MonoBehaviour
{
    public float xpValue;

    public void Setup(Color color, float scale, float xp)
    {
        GetComponent<Renderer>().material.color = color;
        transform.localScale = Vector3.one  * scale;
        xpValue = xp;
    }
}
