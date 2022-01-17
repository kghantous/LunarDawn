using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BattleUnit : MonoBehaviour
{
    [SerializeField] LunarBase Base;
    [SerializeField] int Level;
    [SerializeField] bool isPlayerUnit;
    public Lunar Lunar { get; set; }
    public void Setup()
    {
     Lunar = new Lunar(Base, Level);

        if (isPlayerUnit)
            GetComponent<Image>().sprite = Lunar.Base.Backsprite;
        else
            GetComponent<Image>().sprite = Lunar.Base.Frontsprite;
    }

 
}
