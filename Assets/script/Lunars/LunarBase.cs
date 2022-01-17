using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Lunar", menuName = "Lunar/New Lunar")]
public class LunarBase : ScriptableObject
{
   [SerializeField] string name;

    [TextArea]
    [SerializeField] string description;


    [SerializeField] Sprite frontsprite;
    [SerializeField] Sprite backsprite;

    [SerializeField] LunarType type1;
    [SerializeField] LunarType type2;

    //Bace Stats
    [SerializeField] int maxHP;
    [SerializeField] int attack;
    [SerializeField] int defense;
    [SerializeField] int spAttack;
    [SerializeField] int spDefense;
    [SerializeField] int speed;

    [SerializeField] List<LearnableMove> learnableMoves;


    

    public string Name
    {
        get { return name;  }
    
    }

  
    public string Description
    {
        get { return description; }

    }

    public Sprite Frontsprite
    {
        get { return frontsprite; }

    }

    public Sprite Backsprite
    {
        get { return backsprite; }

    }


    public LunarType Type1
    {
        get { return type1; }

    }


    public LunarType Type2
    {
        get { return type2; }

    }


    public int MaxHP
    {
        get { return maxHP; }

    }

    public int Attack
    {
        get { return attack; }

    }

    public int Defense
    {
        get { return defense; }

    }

    public int SpAttack
    {
        get { return spAttack; }

    }

    public int SpDefense
    {
        get { return spDefense; }

    }

    public int Speed
    {
        get { return speed; }

    }
}

[System.Serializable]
public class LearnableMove
{
    [SerializeField] Movebase moveBase;
    [SerializeField] int level;

    public Movebase Base
    {
        get { return moveBase; }
    }

    public int Level
    {
        get { return level; }
    }

    public List<LearnableMove> LearnableMoves
    {
        get { return LearnableMoves; }
    }
}

public enum LunarType
{
    None,
    Normal,
    Fire,
    Water,
    Grass,
    Flying,
    Fighting,
    Poison,
    Electric,
    Ground,
    Rock,
    Psychic,
    Ice,
    Bug,
    Ghost,
    Steel,
    Dragon,
    Dark,
    Fairy,
    Cosmic,
    Sound,
    Tech
}