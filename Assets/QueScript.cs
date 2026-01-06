using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class QueScript : MonoBehaviour
{
    public player play;
    public TextMeshProUGUI ques;
    //public level levelEnd;
    public coinManager cm;
    public TMP_InputField answerInput;


    private int ind;
    private string[] questions = new string[] { "que-1", "que-2", "que-3", "que-4", "bonus que-5", "que-6", "que-7", "que-8", "que-9", "bonus que-10", "que-11", "que-12", "que-13", "que-14", "bonus que-15", "que-16", "que-17", "que-18", "que-19", "bonus que-20" };
    private string[] answers = new string[] { "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0" };
    //private string[] bonus_que = new string[] {"bonus que-1", "bonus que-2", "bonus que-3", "bonus que-4" };
    //private string[] bonus_ans = new string[] { "0", "0", "0", "0" };
    //private int bonus=0;
    private int que_cnt = 0;


    // Start is called before the first frame update
    void Update()
    {
        // Check if the 'Enter' key is pressed
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
        {
            // Call your custom function here
            OnEnterKeyPressed();
        }
    }

    public void Setup(int queNo)
    {
        gameObject.SetActive(true);
        ind = queNo;
        ques.text = questions[queNo];
        que_cnt++;  //5
    }


    public void ReadAns()
    {
        string answer = answerInput.text;
        answerInput.text = "";
        //Debug.Log("read ans");
        if (answer == answers[ind])
        {
            cm.coinCount++;
        }
        else
        {
            cm.coinCount--;
            if(que_cnt%5 == 0 && que_cnt>0)
            {
                cm.coinCount++;
            }
        }
        //bonus_ques();
    }
    /*public void bonus_ques()
    {
        if ((que_cnt % 5) == 0 && que_cnt > 0)
        {
            gameObject.SetActive(true);
            ques.text = bonus_que[bonus];
            bonus++;
            string bonus_answer = answerInput.text;
            if (bonus_answer == bonus_ans[bonus])
            {
                cm.coinCount++;
            }
        }
    }*/
    void OnEnterKeyPressed()
    {
        // Add your logic here
        //Debug.Log("Enter key pressed!");
        gameObject.SetActive(false);

    }
}
