using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Prop : MonoBehaviour
{
    public int id;
    public Rigidbody2D rb;
    public bool flag = false;
    public GameObject nextProp;


    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Prop"))
        {
            AudioManager.PlayAudio(this.gameObject, "Food_Compound");
            if (id == collision.gameObject.GetComponent<Prop>().id && nextProp != null && rb.velocity.magnitude > collision.gameObject.GetComponent<Prop>().rb.velocity.magnitude && gameObject.GetComponent<Prop>().flag == false && collision.gameObject.GetComponent<Prop>().flag == false)
            {
                collision.gameObject.GetComponent<Prop>().flag = true;
                gameObject.GetComponent<Prop>().flag = true;
                Destroy(collision.gameObject);
                GameObject.Find("PropManager").GetComponentInParent<PropManager>().CreateProp(nextProp, transform.position, rb.velocity * 0.8f);
                Destroy(gameObject);
            }
        }
    }
}
