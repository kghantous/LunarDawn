using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class BattleHUD : MonoBehaviour
{
    [SerializeField] public Text nameText;
    [SerializeField] public Text levelText;
    [SerializeField] public HPBar hpBar;

    public void SetData(Lunar lunar)
    {
        nameText.text = lunar.Base.Name;
        levelText.text = "Lvl " + lunar.Level;
        hpBar.SetHP((float)lunar.HP / lunar.MaxHP);
    }

}
