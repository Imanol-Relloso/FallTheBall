using System;
using Unity.VisualScripting;
using UnityEngine;

public class BallShadow : MonoBehaviour
{
    [SerializeField]
    private GameObject shadow;
    
    [SerializeField]
    private LayerMask floorMask;
    
    private GameObject lastShadow;

    public void ShadowRaycast()
    {
        if (Physics.Raycast(transform.position, Vector3.down, out RaycastHit hit, 1000f, floorMask))
        {
            Destroy(lastShadow);
            
            if (hit.transform.GetComponent<Floor>())
                lastShadow = Instantiate(shadow, hit.point + new Vector3(0,0.1f,0), shadow.transform.rotation);
        }
    }

    public void DeleteShadow()
    {
        Destroy(lastShadow);
    }
}
