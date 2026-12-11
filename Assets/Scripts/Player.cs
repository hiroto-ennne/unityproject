using System.Collections;
using System.Collections.Generic;
using UnityEngine;
//using UnityEngine.InputSystem;
//using static UnityEngine.EventSystems.StandaloneInputModule;

public class Player : MonoBehaviour
{
    //private InputAction _inputMove;

    public GameObject resetUI;
    private bool isGameover = false;
    // Start is called before the first frame update
    void Start()
    {
        //inputMove = InputSystem.actions.FindAction("Move");
    }

    // Update is called once per frame
    // Update is called once per frame
    void Update()
    {
        float speed = 8.0f; //1•bŠÔ‚É3D‹óŠÔ‚ð1ˆÚ“®‚·‚é

        float x = Input.GetAxisRaw("Horizontal");
        this.transform.position -= Vector3.left * x * speed * Time.deltaTime;

        var ball = GameObject.Find("Ball");
        if ((ball.transform.position.y < 2) && !isGameover)
        {
            isGameover = true;
            Instantiate(resetUI);
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        var layerName = LayerMask.LayerToName(collision.gameObject.layer);
        if (layerName == "Ball")
        {
            Vector3 v = collision.rigidbody.velocity;
            Vector3 ballv = Vector3.Normalize(new Vector3(v.x, 1, 1));
            collision.rigidbody.velocity = ballv * 50;
        }
    }
}
