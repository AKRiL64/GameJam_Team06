using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class StringQTEOverlayData
{
    public string name;
    public GameObject overlay;
}

public class QTEOverlayDatasSo: ScriptableObject
{
    [SerializeField] public List<StringQTEOverlayData> overlays; 
}
