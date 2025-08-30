using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GemFactory : MonoBehaviour
{
    public static GemFactory Instance;

    public Gem gemPrefab;

    public void Initialize()
    {
        Instance = this;
    }

    public Gem GetGem(Transform parent = null)
    {
        var gem = Instantiate(gemPrefab, parent);
        return gem;
    }

    public void OnDestroy()
    {
        Instance = null;
    }
}