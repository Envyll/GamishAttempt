using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Instakill : RunOnTouch
{
    public override void Run(Player p)
    {
        p.HPControl.Kill();
    }
}
