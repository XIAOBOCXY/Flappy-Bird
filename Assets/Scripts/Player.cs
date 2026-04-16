using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

public class Player : MonoBehaviour
{
    public Rigidbody2D rigidbodyBird;
    public Animator ani;
    public float Force = 200f;
    // Start is called before the first frame update
    private bool death = false;

    public delegate void DeathNotify();
    public event DeathNotify OnDeath;
    private Vector3 initPos;

    public UnityAction<int> OnScore;
    

    void Start()
    {
        // this.ani = GetComponent<Animator>();
        this.Idle();
    }
    public void Init()
    {
        this.transform.position = initPos;
        this.Idle();
        this.death = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (death)
        {
            return;
        }
        if (Input.GetMouseButtonDown(0))
        {
            rigidbodyBird.velocity = Vector2.zero;
            rigidbodyBird.AddForce(new Vector2(0, Force),ForceMode2D.Force);
        }
    }

    public void Idle()
    {
        this.rigidbodyBird.simulated = false;
        this.ani.SetTrigger("Idle");
    }

    public void Fly()
    {
        this.rigidbodyBird.simulated = true;
        this.ani.SetTrigger("Fly");
    }

    public void Die()
    {
        this.death = true;
        if(this.OnDeath != null)
        {
            this.OnDeath();
        }
    }

    void OnTriggerEnter2D(Collider2D other) {
        Debug.Log("OnTriggerEnter2D:" + other.gameObject.name + " " + gameObject.name + " " + Time.time);
        if (other.gameObject.name == "ScoreArea")
        {
            
        }
        else this.Die(); 
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        Debug.Log("OnTriggerExit2D:" + other.gameObject.name + " " + gameObject.name + " " + Time.time);
        if (other.gameObject.name == "ScoreArea")
        {
            if (this.OnScore != null)
            {
                this.OnScore(1);
            }
        }
    }
}
