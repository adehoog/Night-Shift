using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.Diagnostics;
using System.Net.Mime;
using System;
using UnityEngine.SceneManagement;

/***************************************************************************************
* 
*    Title: How to make a countdown timer in Unity (in minutes + seconds)
*    Author: John French
*    Edited: Nicole Telesz (04/04/2022)
*    Date: February 25, 2020
*    Code version: 1.0
*    Availability: https://gamedevbeginner.com/how-to-make-countdown-timer-in-unity-minutes-seconds/
*
***************************************************************************************/

public class NewTimer : MonoBehaviour
{
    public float timeRemaining;
    public float timeRemainingAgain;
    public float resetTime;
    public bool timerIsRunning = false;
    public Text timeText;
    // [SerializeField] public GameObject death;
    [SerializeField] public GameObject health3;
    [SerializeField] public GameObject health2;
    [SerializeField] public GameObject health1;
    public int gameOverLevel;
    public int gameCompletedLevel;
    bool end = false;

    private void Start()
    {
        // Starts the timer automatically
        if (Lives.get() == 2){
            health3.SetActive(false);
        }
        if (Lives.get() == 1){
            health3.SetActive(false);
            health2.SetActive(false);
        }
        TasksCompleted.reset();
        timerIsRunning = true;
    }

    void Update()
    {
        // GameObject.Find("ValueText").GetComponent<Text>().text = "Lives: " + Lives.get();
        if (TasksCompleted.completed()){
            StartCoroutine(WaitForSceneLoad(false));
        }
        if (timerIsRunning && !end)
        {
            if (timeRemaining > 0)
            {
                timeRemaining -= Time.deltaTime;
                DisplayTime(timeRemaining);
            }
            else
            {
                //Debug.Log("Time has run out!");
                timeRemaining = 0;
                timerIsRunning = false;
                // death.tag = "Death";
                timeRemaining = timeRemainingAgain;
                TakeDamage();
                Invoke(nameof(Start), resetTime);
            }
        }
    }

    void DisplayTime(float timeToDisplay)
    {
        timeToDisplay += 1;

        float minutes = Mathf.FloorToInt(timeToDisplay / 60);
        float seconds = Mathf.FloorToInt(timeToDisplay % 60);

        timeText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    private void TakeDamage()
    {
        if (health3.activeInHierarchy)
        {
            health3.SetActive(false);
            Reset(1);
        }
        else if (health2.activeInHierarchy)
        {
            health2.SetActive(false);
            Reset(2);
        }
        else
        {
            health1.SetActive(false);
            //Invoke(nameof(GameOver), 10.0f);
            StartCoroutine(WaitForSceneLoad(true));
        }
    }

    private void GameOver(){
        SceneManager.LoadScene(gameOverLevel);
    }

    private IEnumerator WaitForSceneLoad(bool died) {
        end = true;
        yield return new WaitForSeconds(3);
        if (died){
            SceneManager.LoadScene(gameOverLevel);
        }
        else {
            SceneManager.LoadScene(gameCompletedLevel);
        }
    }

    private void Reset(int deaths){
        // yield return new WaitForSeconds(resetTime);
        if (deaths == 1){
            Lives.set(2);
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
        if (deaths == 2){
            Lives.set(1);
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}