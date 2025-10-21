using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChildGrapple : MonoBehaviour
{
    public Grapple grapple;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        grapple.OnCatch(collision);
    }
}
