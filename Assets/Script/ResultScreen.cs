using UnityEngine;

public class ResultScreen : MonoBehaviour
{
    [SerializeField]private GameObject youWonPanel;
    [SerializeField]private GameObject youLostPanel;

    public void ShowResult(bool isWon)
    {
        if(isWon)
        {
            youWonPanel.gameObject.SetActive(true);
            youLostPanel.gameObject.SetActive(false);
        }
        else
        {
            youLostPanel.gameObject.SetActive(true);
            youWonPanel.gameObject.SetActive(false);
        }
    }
}
