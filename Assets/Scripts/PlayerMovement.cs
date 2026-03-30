using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField]
    public Rigidbody rb;
    public float speed;
    private int count;
    public Text scoreBox;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        count = 0;
        scoreBox.text = "Score : " + count.ToString();
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        float horizontalmove = Input.GetAxis("Horizontal");
        float verticalmove = Input.GetAxis("Vertical");

        Vector3 movement = new Vector3(horizontalmove, 0.0f, verticalmove);
        rb.AddForce(movement);

    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag("coins"))
        {
            other.gameObject.SetActive(false);
            count = count + 1;
            SetCount();
        }
    }

    void SetCount()
    {
        scoreBox.text = "Score : " + count.ToString();
        if (count >= 6)
        {
            SceneManager.LoadScene("YouWin");
        }
    }

}
