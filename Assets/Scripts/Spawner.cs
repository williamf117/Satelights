using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    public float spawnrate = 1;//satelightes added per second
    float minhight = 1000;
    float maxHight = 2000;
    [SerializeField]
    GameObject sat;
    List<GameObject> sats = new List<GameObject>();
    // Start is called before the first frame update
    void Start()
    {
        InvokeRepeating("spawn", 2.0f, 1 / spawnrate);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void spawn()
    {
        if (sats.Count < 1000)
        {
            float spawnAltitude = Random.Range(minhight, maxHight);
            Debug.Log(spawnAltitude);
            sats.Add (Instantiate(sat, new Vector3(0, 0, spawnAltitude), new Quaternion()));
        }
        
    }
}
