using GameCORE.Armament;
using System;
using System.Collections.Generic;
using System.Text;
using GameCORE.Characters;

namespace GameCORE.Combat
{
    public class HealingCalculator
    {
        public static int CalculateHealing(AshBorn AshBorn, Move Magic, Weapon Weapon)
        {
            int HealingAmount = (int)((AshBorn.Mind * 0.5 + Magic.BasePower) * Weapon.MindMultiplier);
            if ((HealingAmount + AshBorn.CurrentVigor) > AshBorn.Vigor)
            {
                int surplus = (HealingAmount + AshBorn.CurrentVigor) - AshBorn.Vigor;
                HealingAmount = HealingAmount - surplus;
            }
            return HealingAmount;
        }
        public static int CalculateEnemyHealing(Enemy Enemy, Move Magic)
        {
            int HealingAmount = (int)(Enemy.Mind * 0.5 + Magic.BasePower);
            if ((HealingAmount + Enemy.CurrentVigor) > Enemy.Vigor)
            {
                int surplus = (HealingAmount + Enemy.CurrentVigor) - Enemy.Vigor;
                HealingAmount = HealingAmount - surplus;
            }
            return HealingAmount;
        }
    }
}
