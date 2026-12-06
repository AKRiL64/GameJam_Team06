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
        StringQTEOverlayData result = data.FirstOrDefault(
            o => o.name == searchName
        );

        if (result == null)
        {
            Debug.LogError($"No QTE overlay entry found with name: '{searchName}'");
            return null;
        }

        if (result.overlay == null)
        {
            Debug.LogError($"QTE overlay '{searchName}' has no prefab assigned in the Inspector!");
            return null;
        }

        return result.overlay;
    }
}