using GameCORE.Enumerations;
using GameCORE.Armament;
using System;
using System.Collections.Generic;
using System.Text;

namespace GameCORE.Player_Classes
{
    public class Hunter : AshBorn  
    {
        public Hunter()  
        {
            classname = "Hunter";
            Vigor = 75;
            CurrentVigor = 75;
            Strength = 10;
            Endurance = 10;
            Mind = 8;
            Speed = 22;
            StartingMana = 50;
            CurrentMana = 50;
            SpecialAbility = "Mark of the Prey";
            GetDescription = "A ruthless tracker and master of ranged combat who never loses sight of their quarry.";


            Weapon = new Weapon { Name = "LongBow", DamageType = DamageType.Physical, BaseDamage = 8, Description = "A longbow used for ranged combat.", StrengthMultiplier = 1.1, MindMultiplier = 1.0, Rarity = Rarity.Common };


            Moves.Add(new Move("Standard Shot", MoveType.Physical, 25, DamageType.Physical, 100, 0, "A standard shot with the longbow\nDamage Type: Physical\nBase Damage: 25\nAccuracy: 100%"));
            Moves.Add(new Move("Snipe", MoveType.Physical, 80, DamageType.Physical, 75, 0, "A precise shot at a distant target\nDamage Type: Physical\nBase Damage: 80\nAccuracy: 75%"));
            Moves.Add(new Magic("Flaming Arrow", MoveType.OffensiveMagic, 35, DamageType.Fire, 15, "An arrow tipped with burning pitch.\nDamage Type: Fire\nBase Damage: 35\nAccuracy: 100%"));
            Moves.Add(new Magic("Poisoned Arrow", MoveType.OffensiveMagic, 30, DamageType.Poison, 10, "An arrow coated with deadly poison.\nDamage Type: Poison\nBase Damage: 30\nAccuracy: 100%"));

            TypeResistance = new Dictionary<DamageType, double>
{
    { DamageType.Physical, 0.9 },   // Resistant (light armor, agile)
    { DamageType.Holy, 1.0 },       // Neutral
    { DamageType.Fire, 1.0 },       // Neutral
    { DamageType.Dark, 1.0 },       // Neutral
    { DamageType.Magic, 1.0 },      // Neutral
    { DamageType.Frost, 1.0 },      // Neutral
    { DamageType.Poison, 0.7 },     // Very resistant (tracker, knows nature)
    { DamageType.Lightning, 0.8 }   // Resistant (agile, avoids)
};
        }

        public bool IsAlive => CurrentVigor > 0;
    }
}