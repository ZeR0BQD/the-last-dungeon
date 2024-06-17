using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Eligo : MonoBehaviour
{
    public float speed;
    Animator animator;
    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter2D(Collider2D collider2D)
    {
        if(collider2D.gameObject.CompareTag("Player"))
        {
            animator.SetBool("isAttack", true);
        }
    }
}
