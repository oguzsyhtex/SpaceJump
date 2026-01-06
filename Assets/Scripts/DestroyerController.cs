using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DestroyerController : MonoBehaviour
{
    public GameObject panel;

    private void OnTriggerEnter2D(Collider2D col)
    {
        Destroy(col.gameObject);
        panel.SetActive(true);
    }
}
