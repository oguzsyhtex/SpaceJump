using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlatformController : MonoBehaviour
{
    private void OnCollisionEnter2D(Collision2D col)
    {
        if (col.gameObject.GetComponent<Rigidbody2D>().velocity.y <= 0)
        {
            col.gameObject.GetComponent<Rigidbody2D>().AddForce(Vector2.up * 60f);
        }
    }
}
