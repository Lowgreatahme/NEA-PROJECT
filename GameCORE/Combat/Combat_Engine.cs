using GameCORE.Armament;
using GameCORE.Characters;
using GameCORE.Enumerations;
using System;
using System.Collections.Generic;
using System.Text;

namespace GameCORE.Combat
{
    public class Combat_Engine
    {
        public string ChosenMove;
        public List<string> TotalCombatMessages = new List<string>();
        public void TurnOrder(Enemy enemy, AshBorn Player, Move move)
        {
          TotalCombatMessages.Clear();

            if (enemy.Speed > Player.Speed || enemy.Speed == Player.Speed)
            {
                ExcecuteEnemyTurn(enemy, Player);
                if (Player.CurrentVigor > 0)
                {
                    ExcecutePlayerTurn(Player, enemy, move);
                }
               
            }
            if (enemy.Speed < Player.Speed)
            {
                ExcecutePlayerTurn(Player, enemy, move);
                if (enemy.CurrentVigor > 0)
                {
                    ExcecuteEnemyTurn(enemy, Player);
                }
                
            }
            
        }
        
        public void ExcecutePlayerTurn(Character Attacker, Character Target, Move move)
        {
            AshBorn PlayerAttacker = (AshBorn)Attacker;
            Enemy EnemyTarget = (Enemy)Target;

            if (move.MoveType == MoveType.Physical)
            {
                
                int damage = DamageCalculator.CalculateDamage(PlayerAttacker, EnemyTarget, PlayerAttacker.Weapon, move);
                EnemyTarget.CurrentVigor = EnemyTarget.CurrentVigor - damage;
                PlayerAttacker.LastDamageDealt = damage;
                TotalCombatMessages.Add($"{PlayerAttacker.Name} used {move.Name} and dealt {damage} damage to {EnemyTarget.Name}!");
            }
            if (move.MoveType == MoveType.OffensiveMagic)
            {
               
                int Magicdamage = MagicDamageCalculator.CalculateMagicDamage(PlayerAttacker, EnemyTarget, move, PlayerAttacker.Weapon);
                EnemyTarget.CurrentVigor = EnemyTarget.CurrentVigor - Magicdamage;
                Attacker.CurrentMana -= move.ManaCost;
                PlayerAttacker.LastDamageDealt = Magicdamage;
                TotalCombatMessages.Add($"{PlayerAttacker.Name} used {move.Name} and dealt {Magicdamage} {move.DamageType} damage to {EnemyTarget.Name}!");
            }
            if (move.MoveType == MoveType.SupportiveMagic)
            {
                int Healing = HealingCalculator.CalculateHealing(PlayerAttacker, move, PlayerAttacker.Weapon);
                PlayerAttacker.CurrentVigor = PlayerAttacker.CurrentVigor + Healing;
                Attacker.CurrentMana -= move.ManaCost;
                TotalCombatMessages.Add($"{PlayerAttacker.Name} used {move.Name} and healed for {Healing} Vigor!");

            }

            
        }
        public void ExcecuteEnemyTurn(Character Attacker, Character Target)
        {
           
             if (Attacker is Enemy)
            {
                Enemy EnemyAttacker = (Enemy)Attacker;
                AshBorn AshBornTarget = (AshBorn)Target;
                EnemyAI enemyAI = new EnemyAI();
                string Enemymove;
                bool loop = true;
                

do
{
    Enemymove = enemyAI.SelectMove(EnemyAttacker, AshBornTarget);

    loop = true;
    for (int i = 0; i < EnemyAttacker.Moves.Count; i++)
    {
        if (EnemyAttacker.Moves[i].Name == Enemymove)
        {
            loop = false;
            break;        
        }
    }

} while (loop);


                for (int x = 0; x < EnemyAttacker.Moves.Count; x++)
                {
                    if (EnemyAttacker.Moves[x].Name == Enemymove)
                    {
                        if (EnemyAttacker.Moves[x].MoveType == MoveType.OffensiveMagic) // ATTACKING MAGIC
                        {
                            ChosenMove = EnemyAttacker.Moves[x].Name;
                            int MagicDamage = MagicDamageCalculator.CalculateEnemyMagicDamage(EnemyAttacker, AshBornTarget, EnemyAttacker.Moves[x]);
                            AshBornTarget.CurrentVigor = AshBornTarget.CurrentVigor - MagicDamage;
                            EnemyAttacker.CurrentMana -= EnemyAttacker.Moves[x].ManaCost;
                            EnemyAttacker.LastDamageDealt = MagicDamage;
                            TotalCombatMessages.Add($"{EnemyAttacker.Name} used {ChosenMove} and dealt {MagicDamage} {EnemyAttacker.Moves[x].DamageType} damage to {AshBornTarget.Name}!");


                            if (AshBornTarget.CurrentVigor <= 0)
                            {
                                TotalCombatMessages.Add($"{EnemyAttacker.Name} used {ChosenMove} and defeated {AshBornTarget.Name}!");
                                break;
                            }
                        }
                        else if (EnemyAttacker.Moves[x].MoveType == MoveType.SupportiveMagic) // HEALING MAGIC
                        {
                            ChosenMove = EnemyAttacker.Moves[x].Name;
                            int Healing = HealingCalculator.CalculateEnemyHealing(EnemyAttacker, EnemyAttacker.Moves[x]);
                            EnemyAttacker.CurrentVigor = EnemyAttacker.CurrentVigor + Healing;
                            EnemyAttacker.CurrentMana -= EnemyAttacker.Moves[x].ManaCost;
                            TotalCombatMessages.Add($"{EnemyAttacker.Name} used {ChosenMove} and healed for {Healing} Vigor!");
                        }
                        else if (EnemyAttacker.Moves[x].MoveType == MoveType.Physical)
                        {
                            ChosenMove = EnemyAttacker.Moves[x].Name;
                            int damage = DamageCalculator.CalculateEnemyDamage(EnemyAttacker, AshBornTarget, EnemyAttacker.Moves[x]); // PHYSICAL ATTACK
                            AshBornTarget.CurrentVigor = AshBornTarget.CurrentVigor - damage;
                            EnemyAttacker.LastDamageDealt = damage;
                            TotalCombatMessages.Add($"{EnemyAttacker.Name} used {ChosenMove} and dealt {damage} damage to {AshBornTarget.Name}!");
                            if (AshBornTarget.CurrentVigor <= 0)
                            {
                                TotalCombatMessages.Add($"{EnemyAttacker.Name} used {ChosenMove} and defeated {AshBornTarget.Name}!");
                                
                                break;
                            }
                            
                        }
                       

                    }
                    
                }
                
                
            }
          
           
        }

        
    }
}
