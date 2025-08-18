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

    public Gem GetGem()
    {
        return Instantiate(gemPrefab);
    }

    private void OnDestroy()
    {
        Instance = null;
    }
}