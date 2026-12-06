using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShadowProcessor: MonoBehaviour
{
    [SerializeField] private float detectionRadius;
    [SerializeField] private float maxTransparancyRadius;
    
    private string shadowLayer = "Shadow";
    
    private void Update()
    {
        Collider[]  colliders = Physics.OverlapSphere(transform.position, detectionRadius, LayerMask.GetMask(shadowLayer));
        List<Shadow> shadows = new List<Shadow>();
        foreach (Collider c in colliders)
        {
            Shadow shadow = c.GetComponent<Shadow>();
        }

        foreach (Shadow shadow in shadows)
        {
            float distance =  Vector3.Distance(shadow.transform.position, transform.position) - maxTransparancyRadius;
            float alpha = (1 - distance / maxTransparancyRadius)*255;
            shadow.SetSpriteAlpha(alpha);
        }
    }
}
