using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Lunar
{
    public LunarBase Base { get; set; }
    public int Level {get; set;}

    public int hpBar { get; set; }
    public int HP { get; set; }

    public Lunar(LunarBase lBase, int lLevel)

    {
        Base = lBase;
        Level = lLevel;
        hpBar = MaxHP;
    }

    public int Attack
    {
        get { return Mathf.FloorToInt((Base.Attack * Level) / 100f) + 5; }
    }

    public int defence
    {
        get { return Mathf.FloorToInt((Base.Defense*Level) / 100f) + 5; }
    }

    public int spAttack {
        get { return Mathf.FloorToInt((Base.SpAttack * Level) / 100f) + 5; }
    }

    public int spDefence
    {
        get { return Mathf.FloorToInt((Base.SpDefense * Level) / 100f) + 5; }
    }

    public int Speed
    {
        get { return Mathf.FloorToInt((Base.Speed * Level) / 100f) + 5; }
    }

    public int MaxHP
    {
        get { return Mathf.FloorToInt((Base.Speed * Level) / 100f) + 10; }
    }
}
