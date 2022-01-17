using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Move
{
    public Movebase Base { get; set;  }

    public int PP { get; set; }

    public Move(Movebase lbase, int pp)
    {
        Base = lbase;
        PP = pp;
    }
}
