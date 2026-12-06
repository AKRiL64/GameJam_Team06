using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class QTEOverlayVariantSupplier: MonoBehaviour 
{
    public List<StringQTEOverlayData> data;

    public static QTEOverlayVariantSupplier Instance;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(this);
        }
    }
    
    public GameObject GetOverlayByName(string searchName)
    {
        return data.First(o => o.name == searchName).overlay;
    }
}