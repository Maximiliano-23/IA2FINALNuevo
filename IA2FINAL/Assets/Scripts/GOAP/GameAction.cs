using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameAction
{
    public string Name { get; set; }
    public Func<WorldStatee, bool> Precondition { get; set; } 
    public Action<WorldStatee> Effect { get; set; } 

    public GameAction(string name, Func<WorldStatee, bool> precondition, Action<WorldStatee> effect)
    {
        Name = name;
        Precondition = precondition;
        Effect = effect;
    }
}
