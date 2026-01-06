using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;


public class PanelController : MonoBehaviour
{
    
    public Text scoreText;
    private float score = 0f;
    public GameObject panel;
    public Transform cam;
    public Rigidbody2D rb;

    void Start()
    {
        Time.timeScale = 1;
    }

    
    void Update()
    {
        if (rb.velocity.y > 0 && rb.transform.position.y > score)
        {
            score = rb.transform.position.y;
        }
        scoreText.text = Mathf.Round(score).ToString();

        if (cam.position.y > rb.transform.position.y + 7f)
        {
            Time.timeScale = 0;
            panel.SetActive(true);
        }
    }

    public void PlayAgain()
    {
        SceneManager.LoadScene(0);
    }
}
