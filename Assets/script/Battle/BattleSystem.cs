using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class BattleSystem : MonoBehaviour


{
    [SerializeField] BattleUnit playerUnit;
    [SerializeField] BattleUnit enemyUnit;
    [SerializeField] BattleHUD playerHUD;
    [SerializeField] BattleHUD enemyHUD;
    [SerializeField] BattleDialogBox dialogBox;
    
    private void Start()
    {
        SetupBattle();
    }



    public void SetupBattle()
    {
        playerUnit.Setup();
        enemyUnit.Setup();
        enemyHUD.SetData(enemyUnit.Lunar);
        playerHUD.SetData(playerUnit.Lunar);

        
        StartCoroutine(dialogBox.TypeDialog($"A wild {playerUnit.Lunar.Base.Name} appered."));
    }
    
}