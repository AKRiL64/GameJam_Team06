using UnityEngine;
using TMPro;
public class QTEReactions : MonoBehaviour
{
   public QTEFloatingLine floatingLinePrefab;
    private string[] playerComeback = { "I told you I was good.Quietly...", "Even my thumb is suprised", "Can I put that on my CV?", "That was a skill","Did I win a chair?I would like to sit down", "Niceee... Now pretend you saw that" };
    private string[] operatorComplaints = { "I blinked. Did you miss it again?", "Should I make the whole circle red?", "The red button is still waiting...", "You and dot should talk", "The red sector has asked to remain anonymous"  };

    public void ShowHit()
    {
        int comeback = Random.Range(0, playerComeback.Length);
        QTEFloatingLine newLine = Instantiate(floatingLinePrefab, transform);
        newLine.lineText.color = Color.cadetBlue;
        newLine.PlayLine(playerComeback[comeback], true);
       
    }
    public void ShowMiss()
    {
        int complaint = Random.Range(0, operatorComplaints.Length);
        QTEFloatingLine newLine = Instantiate(floatingLinePrefab, transform);
        newLine.lineText.color = Color.orangeRed;
        newLine.PlayLine(operatorComplaints[complaint], false);
      
    }

   
    }

