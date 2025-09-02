using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MedFactory : MonoBehaviour
{
    public static MedFactory Instance;
    
    public Med medPrefab;

    public void Initialize()
    {
        Instance = this;
    }

    public Med GetMed(Transform parent = null)
    {
        var med = Instantiate(medPrefab, parent);
        return med;
    }
    
    public void OnDestroy()
    {
        Instance = null;
    }
}
