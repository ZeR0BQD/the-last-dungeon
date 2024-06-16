using System.Collections;
using System.Collections.Generic;
using Microsoft.Unity.VisualStudio.Editor;
using Unity.VisualScripting;
using UnityEngine;
using Image = UnityEngine.UI.Image;

public class AvatarUI : MonoBehaviour
{
    Image imageAvatar;
    PlayerHeal playerHeal;
    Sprite[] spriteArray;
    void Start()
    {
        spriteArray = Resources.LoadAll<Sprite>("UI/Hub/LambHeadHurt");
        playerHeal = GameObject.Find("Player").GetComponent<PlayerHeal>();
    }

    void Update()
    {
        if (playerHeal.currentHeal >= 75f)
        {
            gameObject.GetComponent<Image>().sprite = spriteArray[0];
        }
        else if (playerHeal.currentHeal >= 40f)
        {
            gameObject.GetComponent<Image>().sprite = spriteArray[1];
        }
        else
        {
            gameObject.GetComponent<Image>().sprite = spriteArray[2];
        }
    }

}