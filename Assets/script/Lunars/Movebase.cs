using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "Move", menuName ="Lunar/creat new move")]

public class Movebase : ScriptableObject
{
    [SerializeField] string name;

    [TextArea]
    [SerializeField] string description;

    [SerializeField] LunarType type;
    [SerializeField] int power;
    [SerializeField] int accuracy;
    [SerializeField] int pp;

    public string Name
    {
        get { return name;}

    }

    public string Description
    {
        get { return description; }

    }

    public LunarType Type
    {
        get { return type; }

    }

    public int Power
    {
        get { return power; }   

    }

    public int Accuracy
    {
        get { return accuracy; }

    }

    public int PP
    {
        get { return pp; }

    }
}
