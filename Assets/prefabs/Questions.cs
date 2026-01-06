using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEditor.Search;
using UnityEngine;
using System;
using UnityEngine.UI;

public class Questions : MonoBehaviour
{
    public TextMeshProUGUI ques;
    public coinManager cm;
    public TMP_InputField answerInput;
    //public bool trigger = false;
    private string[] questions = new string[] {"que-1", "que-2", "que-3", "que-4", "que-5", "que-6", "que-7", "que-8", "que-9", "que-10", "que-11", "que-12", "que-13", "que-14", "que-15", "que-16", "que-17", "que-18", "que-19", "que-20", "bonus_que-1", "bonus_que-2", "bonus_que-3", "bonus_que-4", "bonus_que-5"};
    private string[] answers = new string[] {"0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", };
    public player player;

    private int ind;
    
    public void setup(int queNo)
    {
        //trigger = true;
        ind = queNo;
        gameObject.SetActive(true);
        ques.text = questions[queNo];
        ReadAnswer();
        //bonus_que();
        //player.SetActive(false);
    }
    private int right_ans=0;
    public void ReadAnswer()
    {
        string answer = answerInput.text ;
        if (answer == answers[ind] && ind%5 != 0)
        {
            Debug.Log("Correct");
            cm.coinCount++;
            //player.ques_count++;
            bonus_que();
        }
        else if(answer == answers[ind] && ind%5 == 0)
        {
            Debug.Log("Correct");
            cm.coinCount++;
            right_ans++;
            bonus_que();
        }
        else if(answer != answers[ind] && ind%5 !=0)
        {
            Debug.Log("wrong");
            cm.coinCount--;
            //player.ques_count++;
            bonus_que();
        }
        else if(answer != answers[ind] && ind%5 ==0)
        {
            Debug.Log("wrong");
            right_ans = 0;
            bonus_que();
        }
    }
    private void bonus_que()
    {
        if(ind>0 && ind%5==0 && ind<25)
        {
            setup((ind%5)+20);
        }
        //player.display_que();
    }
    /*public void ReadString(string s)
    {
        if(s == answers[ind]) 
        {
            Debug.Log("Correct");
            cm.coinCount++;
            right_ans += 1;

        }
        else
        {
            Debug.Log("Wrong");
            cm.coinCount--;
            right_ans = 0;
        }
        //trigger = false;
        if (ind%5 == 0 && ind > 0)
        {
            setup((ind%5)+20);
        }
        gameObject.SetActive(false);
       // player.SetActive(true);
        
    }*/
    

   /* private void bonus()
    {
        if(ind%5 == 0) 
        {
            gameObject.SetActive(true);
            ques.text = bonus_questions[ind%5];
            player.SetActive(false);
  
        }
    }*/



}
