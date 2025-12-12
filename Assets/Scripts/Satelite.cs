using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Satelite : MonoBehaviour
{
    Vector3 startvelocity;
    GameObject Earth;
    Rigidbody rb;
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        Earth = GameObject.Find("Earth");
        
        rb.velocity=CalculateStatVelocity();
    }

    Vector3 CalculateStatVelocity()
    {
        float distence = Mathf.Abs((transform.position - Earth.transform.position).magnitude);
        float v = Mathf.Sqrt((6.7f * Earth.transform.localScale.x) / distence);
        Vector3 vel = new Vector3();
       int flip= Random.Range(0, 2);
        if (flip == 1)
        {
            vel.x = v * 14;
        }
        else
        {
            vel.y = v * 14;
        }
        return vel;
    }
    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnCollisionEnter(Collision collision)
    {
        Destroy(gameObject);
    }
}
