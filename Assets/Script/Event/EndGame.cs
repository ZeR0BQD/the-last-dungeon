using TMPro;
using UnityEngine;

public class EndGame : MonoBehaviour
{
    private void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        PlayerHeal playerHeal = playerObj != null ? playerObj.GetComponent<PlayerHeal>() : null;

        bool isVictorious = playerHeal != null && playerHeal.IsAlive;

        GameObject fillRed = GameObject.Find("FillRed");
        GameObject resultObj = GameObject.Find("Result");
        TextMeshProUGUI resultText = resultObj != null ? resultObj.GetComponent<TextMeshProUGUI>() : null;

        if (isVictorious)
        {
            if (fillRed != null) fillRed.SetActive(false);
            if (resultText != null) resultText.text = "Chiến thắng";
        }
        else
        {
            if (resultText != null) resultText.text = "Thất bại";
        }

        Time.timeScale = 0f;
    }
}
