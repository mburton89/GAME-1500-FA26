using UnityEngine;
using TMPro;
public class TimerManager : MonoBehaviour
{

    public TMP_Text TimerText;
    private float elaspedTime = 0f;
    private bool isrunning = true;
    int miliseconds;
    int seconds;
    int minutes;




    // Update is called once per frame
    void Update()
    {
        
        if(isrunning)
        {
            elaspedTime += Time.deltaTime;

            miliseconds = Mathf.FloorToInt((elaspedTime * 100f) % 100f);
            seconds = Mathf.FloorToInt(elaspedTime % 60f);
            minutes = Mathf.FloorToInt(elaspedTime / 60f);

            if (TimerText != null)
            {
                TimerText.text = string.Format("{0:00}:{1:00}:{2:00}", minutes, seconds, miliseconds);
            }
        }
    }

    public void StopTimer()
    {
        isrunning = false;
    }

}
