using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Timer : MonoBehaviour
{
    public float startingTime;
    float actualTime = 0f;
    public Text CountDown;

    // Start is called before the first frame update
    void Start()
    {
        actualTime = startingTime;
    }

    // Update is called once per frame
    void Update()
    {
        actualTime -= 1 * Time.deltaTime;
        CountDown.text = "Timer : " + actualTime.ToString("0");
        if(actualTime <= 0)
        {
            actualTime = 0;
            SceneManager.LoadScene("GameOver");
        }

    }
}
