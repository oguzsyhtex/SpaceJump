using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    public Transform player;

    public Transform bgCenter;

    
    void FixedUpdate()
    {
        if (player.position.y>=transform.position.y)
        {
            transform.position = new Vector3(transform.position.x, player.position.y, transform.position.z);
        }
        if (transform.position.y >= bgCenter.position.y + 10.8f)
        {
            bgCenter.position = new Vector2(
                bgCenter.position.x, transform.position.y + 10.8f);
        }
    }
}
