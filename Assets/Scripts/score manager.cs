using UnityEngine;
using TMPro;

public class scoremanager : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI scoretext;

    int score;



    public void addscore(int additionalscore)
    {
     score += additionalscore;
     scoretext.text = "score: " + score;   


    }

  
}


