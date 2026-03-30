using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Instantiated : MonoBehaviour
{

    public GameObject spherePrefab;
    float space = 0.5f;
    GameObject[] spheres = new GameObject[10];
    // Start is called before the first frame update
    void Start()
    {
        for (int i = 0; i < spheres.Length; i++)
        {
            GameObject sphere = Instantiate(spherePrefab);
            spheres[i] = sphere;
            sphere.transform.position = new Vector3(i + (space * i), sphere.transform.position.y);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
