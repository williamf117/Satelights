using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Planet : MonoBehaviour
{
  //  public float gravity=100;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnTriggerStay(Collider other)
    {
        Rigidbody otherRigidbody = other.gameObject.GetComponent<Rigidbody>();
        if (otherRigidbody)
        {
            Vector3 difference = this.gameObject.transform.position - other.gameObject.transform.position;

            float dist = difference.magnitude;
            float gravity = 6.7f * (transform.localScale.x * other.gameObject.transform.localScale.x*200);
            Vector3 gravityDirection = difference.normalized;
            Vector3 gravityVector = (gravityDirection * gravity) / (dist * dist);

            otherRigidbody.AddForce(gravityVector, ForceMode.Acceleration);

        }
    }
}
