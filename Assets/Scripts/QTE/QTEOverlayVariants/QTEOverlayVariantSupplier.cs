using System.Linq;
using UnityEngine;

public class QTEOverlayVariantSupplier: MonoBehaviour 
{
    public QTEOverlayDatasSo data;

    public GameObject GetOverlayByName(string searchName)
    {
        return data.overlays.First(o => o.name == searchName).overlay;
    }
}