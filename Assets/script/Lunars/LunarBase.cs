using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

[CreateAssetMenu(fileName = "Lunar", menuName = "Lunar/Create new Lunar")]
public class LunarBace : ScriptableObject
{
   [SerializeField] string name;

    [TextArea]
    [SerializeField] string Decription;


    [SerializeField] Sprite frontsprite;
    [SerializeField] Sprite backsprite;

    [SerializeField] LunarType type1;
    [SerializeField] LunarType type2;

    //Bace Stats
    [SerializeField] int MaxHP;
    [SerializeField] int Attack;
    [SerializeField] int Defence;
    [SerializeField] int SpAttack;
    [SerializeField] int SpDefence;
    [SerializeField] int Speed;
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