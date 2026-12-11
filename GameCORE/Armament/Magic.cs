using System;
using System.Collections.Generic;
using System.Text;
using GameCORE.Enumerations;

namespace GameCORE.Armament
{
    public class Magic : Move
    {


        

    
    public Magic(string name, MoveType moveType, int basePower, DamageType damageType, int manaCost, string description)
    : base(name, moveType, basePower, damageType, 100, manaCost, description)
        {
        ManaCost = manaCost;
        Description = description;
    }
    }
}
