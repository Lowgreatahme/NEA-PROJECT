using GameCORE.Armament;
using GameCORE.Enumerations;
using System;
using System.Collections.Generic;
using System.Text;

namespace GameCORE.Player_Classes
{
    public class GraveKeeper : AshBorn  
    {
        public GraveKeeper()  
        {
            classname = "Grave Keeper";
            Vigor = 90;
            CurrentVigor = 90;
            Strength = 14;
            Endurance = 16;
            Mind = 12;
            Speed = 8;
            StartingMana = 100;
            CurrentMana = 100;
            SpecialAbility = "Soul Harvest";
            GetDescription = "A solemn sentinel of the dead who draws power from burial grounds and commands restless spirits.";
            Weapon = new Weapon { Name = "Shovel", DamageType = DamageType.Physical, BaseDamage = 5, Description = "A sturdy shovel used for digging graves.", StrengthMultiplier = 1.2, MindMultiplier = 1.0, Rarity = Rarity.Common };
            
            Moves.Add(new Move("Shovel Strike", MoveType.Physical, 30, DamageType.Physical, 95, 0, "A sturdy strike with the shovel\nDamage Type: Physical\nBase Damage: 30\nAccuracy: 95%"));
            Moves.Add(new Move("Wraith Grip", MoveType.Physical, 40, DamageType.Dark, 85, 0, "A chilling grip from a restless spirit\nDamage Type: Dark\nBase Damage: 40\nAccuracy: 85%"));
            Moves.Add(new Magic("Crucify", MoveType.OffensiveMagic, 50, DamageType.Holy, 100, "A divine punishment upon the undead.\nDamage Type: Holy\nBase Damage: 50\nAccuracy: 100%"));
            Moves.Add(new Magic("Undeath Steal", MoveType.SupportiveMagic, 50, DamageType.Dark, 100, "Drains life force from the undead.\nDamage Type: Dark\nBase Damage: 50\nAccuracy: 100%"));
    

            TypeResistance = new Dictionary<DamageType, double>
            {
    { DamageType.Physical, 0.8 },   // Resistant
    { DamageType.Holy, 1.2 },       // Weak (undead theme)
    { DamageType.Fire, 0.9 },       // Resistant
    { DamageType.Dark, 0.7 },       // Very resistant
    { DamageType.Magic, 1.0 },      // Neutral
    { DamageType.Frost, 1.1 },      // Slightly weak
    { DamageType.Poison, 0.85 },    // Resistant
    { DamageType.Lightning, 1.0 }   // Neutral
}; 

            
        }

        public bool IsAlive => CurrentVigor > 0;
    }
}