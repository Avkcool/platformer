using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class movement : MonoBehaviour
{
    Rigidbody2D rb;
    public GameObject player;
    public Animator animatior;
    public Animator jumpp;
    public static bool isRun = false;
    public static bool isJump = false;
    public GameObject pcamera;
    // Start is called before the first frame update
    void Start()
    {
        rb = player.GetComponent<Rigidbody2D>();
        pcamera.transform.position = new Vector3(player.transform.position.x, player.transform.position.y, -10f);
    }

    // Update is called once per frame
    void Update()
    {
        if(rb != null)
        {
            animatior.SetBool("isRun", isRun);
            jumpp.SetBool("isJump", isJump);
            Move();
        }
    }
    void Move()
    {
        if (Input.GetKey(KeyCode.Space))
        {
            isJump = true;
            rb.velocity = new Vector3(rb.velocity.x, 10f);
        }
        else
        {
            isJump = false;
        }
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.A)){
            if (isJump != false)
            {
                isRun = false;
            }
            else
            {
                isRun = true;
            }
            if (Input.GetKey(KeyCode.D))
            {
                rb.transform.localScale = new Vector3(1f, 1f, 1f);
                rb.transform.position += Vector3.right * 7f * Time.deltaTime;
            }
            else if (Input.GetKey(KeyCode.A))
            {
                rb.transform.localScale = new Vector3(-1f, 1f, 1f);
                rb.transform.position += Vector3.left * 7f * Time.deltaTime;
            }
        }
        else
        {
            isRun = false;
        }
        
    }
}

