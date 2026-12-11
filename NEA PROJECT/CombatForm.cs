using GameCORE;
using GameCORE.Armament;
using GameCORE.Characters;
using GameCORE.Combat;
using GameCORE.Enumerations;
using GameDATA;
using Microsoft.VisualBasic.Logging;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Windows.Forms;

namespace NEA_PROJECT
{

    public partial class CombatForm : Form
    {

        int TurnNum = 1;
        string battleLog = "";
        int CurrentWave = 1;


        public List<Enemy> Enemies = new List<Enemy>(); //List of enemies loaded from the JSON file
        public Enemy Enemy1;
        
        public void ActiveTurn(Move SelectedMove)
        {
            Combat_Engine combat_Engine = new Combat_Engine();






            if (Player.CurrentMana < SelectedMove.ManaCost)
            {
                combat_Engine.ExcecuteEnemyTurn(Enemy1, Player);
                BattleLog.Text = "Not Enough Mana!";
                HP_Label_Change(Player);
                MP_Label_Change(Player);
                return;
            }

            

            combat_Engine.TurnOrder(Enemy1, Player, SelectedMove);

            if (Player.CurrentVigor <= 0)
            {
                DisableButtons();
                Display_Panel.Controls.Clear();
                GAMEOVER();
            }

            battleLog = $"Battle Log:{Environment.NewLine}" + $"{Enemy1.Name} HP: {Enemy1.CurrentVigor}{Environment.NewLine}" + $"{Player.Name} HP: {Player.CurrentVigor} and MP: {Player.CurrentMana}";
            battleLog += Environment.NewLine + string.Join(Environment.NewLine, combat_Engine.TotalCombatMessages);

            BattleLog.Text = battleLog;
            HP_Label_Change(Enemy1);
            MP_Label_Change(Enemy1);
            HP_Label_Change(Player);
            MP_Label_Change(Player);

            if (Enemy1.CurrentVigor <= 0)
            {
                BattleLog.Text += "\r\n Victory!";
                Combat_Button.Visible = false;
                Magic_Button.Visible = false;
                Act_Button.Visible = false;
                Items_Button.Visible = false;

                Button NextWaveButton = new Button();
                NextWaveButton.Size = new Size(120, 40);
                NextWaveButton.Text = "Next Wave";
                Display_Panel.Controls.Add(NextWaveButton);
                NextWaveButton.Location = new Point(0, 0);
                NextWaveButton.Visible = true;
                NextWaveButton.BringToFront();
            
                NextWaveButton.Click += (s, args) =>
                {
                    
                    CurrentWave++;
                    wavesManager.IncrementEnemiesDefeated();
                    wavesManager.IncrementWave();
                    TurnNum = 1;

                    wavesManager.CurrentWave = CurrentWave;

                   

                    if (Enemies != null && Enemies.Count > 0)
                    {



                        Enemy1 = wavesManager.SelectEnemyForWave();
                        FindEnemyWeakness(Enemy1);
                        EnemyName_Label.Text = "Enemy: " + Enemy1.Name + " | Weaknesses - " + Enemy1.weaknesses;

                        BattleLog.Text = battleLog = $"Battle Log:\r\n" + $"{Enemy1.Name} HP: {Enemy1.CurrentVigor}\r\n" + $"{Player.Name} HP: {Player.CurrentVigor} and MP: {Player.CurrentMana}";

                        

                        HP_Label_Change(Enemy1);
                        MP_Label_Change(Enemy1);
                        HP_Label_Change(Player);
                        MP_Label_Change(Player);

                        Display_Panel.Controls.Clear();




                        EnableMainButtons();

                    }
                    else
                    {
                        BattleLog.Text = "No enemies loaded";
                    }
                




                }
            ;

                if (Player.CurrentVigor <= 0)
                {
                    BattleLog.Text += "\r\nLost!";
                    return;

                    DisableButtons();
                    Display_Panel.Controls.Clear();
                }

                

            }

            TurnNum++;

            Floor_Label.Text = "Floor: " + CurrentWave + " | Turn: " + TurnNum;
        }




        private WavesManager wavesManager;

        public CombatForm()
        {
            InitializeComponent();
            Enemies = JsonLoader.LoadEnemies("JSON Files\\EnemyData.json");
            
            
            wavesManager = new WavesManager(Player, Enemies, CurrentWave);





            if (Enemies != null && Enemies.Count > 0)
            {



                Enemy1 = wavesManager.SelectEnemyForWave();
                FindEnemyWeakness(Enemy1);
                EnemyName_Label.Text = "Enemy: " + Enemy1.Name + "| Weaknesses - " + Enemy1.weaknesses;

                BattleLog.Text = battleLog = $"Battle Log:\r\n" +
        $"{Enemy1.Name} HP: {Enemy1.CurrentVigor}\r\n" +
        $"{Player.Name} HP: {Player.CurrentVigor} and MP: {Player.CurrentMana}";
                HP_Label_Change(Enemy1);
                MP_Label_Change(Enemy1);
                HP_Label_Change(Player);
                MP_Label_Change(Player);
            }
            else
            {
                BattleLog.Text = "No enemies loaded";
            }
        }
        public AshBorn Player = PlayerCreator.Player; //Carries over the saved character from CharacterCreator
        public JSONLoader JsonLoader = new JSONLoader(); //Creates a new instance of the JSONLoader class to load the JSON data




        private void Combat_Button_Click(object sender, EventArgs e)
        {


            DisableButtons();
            Button Move1 = new Button();
            Button Move2 = new Button();
            Button Move3 = new Button();
            Button Move4 = new Button();
            int CurrentX = Move1.Location.X;
            int CurrentY = Move1.Location.Y;
            int MovesMade = 0;

            if (Player.Moves[0].MoveType == MoveType.Physical)
            {

                Move1.Size = new Size(120, 40);
                Move1.Text = Player.Moves[0].Name;
                Display_Panel.Controls.Add(Move1);
                MoveDescription(Move1, Player.Moves[0]);


                MovesMade++;
            }
            if (Player.Moves[1].MoveType == MoveType.Physical)
            {

                Move2.Size = new Size(120, 40);
                Move2.Text = Player.Moves[1].Name;
                Display_Panel.Controls.Add(Move2);
                MoveDescription(Move2, Player.Moves[1]);
                if (MovesMade == 1)
                {
                    Move2.Location = new Point(CurrentX, CurrentY + 40);
                }
                MovesMade++;
            }
            if (Player.Moves[2].MoveType == MoveType.Physical)
            {

                Move3.Size = new Size(120, 40);
                Move3.Text = Player.Moves[2].Name;
                Display_Panel.Controls.Add(Move3);
                MoveDescription(Move3, Player.Moves[2]);
                if (MovesMade == 2)
                {
                    Move3.Location = new Point(CurrentX, CurrentY + 80);
                }

                else if (MovesMade == 1)
                {
                    Move3.Location = new Point(CurrentX, CurrentY + 40);
                }
                MovesMade++;
            }
            if (Player.Moves[3].MoveType == MoveType.Physical)
            {

                Move4.Size = new Size(120, 40);
                Move4.Text = Player.Moves[3].Name;
                Display_Panel.Controls.Add(Move4);
                MoveDescription(Move4, Player.Moves[3]);
                if (MovesMade == 3)
                {
                    Move4.Location = new Point(CurrentX, CurrentY + 120);
                }
                else if (MovesMade == 2)
                {
                    Move4.Location = new Point(CurrentX, CurrentY + 80);
                }
                else if (MovesMade == 1)
                {
                    Move4.Location = new Point(CurrentX, CurrentY + 40);
                }
                MovesMade++;

            }






            Move1.Click += (s, args) =>
        {
            Display_Panel.Controls.Clear();
            ActiveTurn(Player.Moves[0]);

            if (Enemy1.CurrentVigor > 0 && Player.CurrentVigor > 0)
            {
                EnableMainButtons();
            }
        };
            Move2.Click += (s, args) =>
            {
                Display_Panel.Controls.Clear();
                ActiveTurn(Player.Moves[1]);

                if (Enemy1.CurrentVigor > 0 && Player.CurrentVigor > 0)
                {
                    EnableMainButtons();
                }
            };
            Move3.Click += (s, args) =>
            {
                Display_Panel.Controls.Clear();
                ActiveTurn(Player.Moves[2]);

                if (Enemy1.CurrentVigor > 0 && Player.CurrentVigor > 0)
                {
                    EnableMainButtons();
                }
            };
            Move4.Click += (s, args) =>
            {
                Display_Panel.Controls.Clear();
                ActiveTurn(Player.Moves[3]);

                if (Enemy1.CurrentVigor > 0 && Player.CurrentVigor > 0)
                {
                    EnableMainButtons();
                }
            };
        }

        private void Magic_Button_Click(object sender, EventArgs e)
        {
            DisableButtons();
            Button Move1 = new Button();
            Button Move2 = new Button();
            Button Move3 = new Button();
            Button Move4 = new Button();
            int CurrentX = Move1.Location.X;
            int CurrentY = Move1.Location.Y;
            int MovesMade = 0;

            if (Player.Moves[0].MoveType == MoveType.OffensiveMagic || Player.Moves[0].MoveType == MoveType.SupportiveMagic)
            {

                Move1.Size = new Size(120, 40);
                Move1.Text = Player.Moves[0].Name;
                Display_Panel.Controls.Add(Move1);
                MoveDescription(Move1, Player.Moves[0]);

                MovesMade++;
            }
            if (Player.Moves[1].MoveType == MoveType.OffensiveMagic || Player.Moves[1].MoveType == MoveType.SupportiveMagic)
            {

                Move2.Size = new Size(120, 40);
                Move2.Text = Player.Moves[1].Name;
                Display_Panel.Controls.Add(Move2);
                MoveDescription(Move2, Player.Moves[1]);
                if (MovesMade == 1)
                {
                    Move2.Location = new Point(CurrentX, CurrentY + 40);
                }
                MovesMade++;
            }
            if (Player.Moves[2].MoveType == MoveType.OffensiveMagic || Player.Moves[2].MoveType == MoveType.SupportiveMagic)
            {

                Move3.Size = new Size(120, 40);
                Move3.Text = Player.Moves[2].Name;
                Display_Panel.Controls.Add(Move3);
                MoveDescription(Move3, Player.Moves[2]);
                if (MovesMade == 2)
                {
                    Move3.Location = new Point(CurrentX, CurrentY + 80);
                }

                else if (MovesMade == 1)
                {
                    Move3.Location = new Point(CurrentX, CurrentY + 40);
                }
                MovesMade++;
            }
            if (Player.Moves[3].MoveType == MoveType.OffensiveMagic || Player.Moves[3].MoveType == MoveType.SupportiveMagic)
            {

                Move4.Size = new Size(120, 40);
                Move4.Text = Player.Moves[3].Name;
                Display_Panel.Controls.Add(Move4);
                MoveDescription(Move4, Player.Moves[3]);
                if (MovesMade == 3)
                {
                    Move4.Location = new Point(CurrentX, CurrentY + 120);
                }
                else if (MovesMade == 2)
                {
                    Move4.Location = new Point(CurrentX, CurrentY + 80);
                }
                else if (MovesMade == 1)
                {
                    Move4.Location = new Point(CurrentX, CurrentY + 40);
                }
                MovesMade++;

            }
            Move1.Click += (s, args) =>
            {
                Display_Panel.Controls.Clear();
                if (Player.CurrentMana < Player.Moves[0].ManaCost)
                {
                    battleLog += Environment.NewLine + Environment.NewLine + "Not Enough Mana";
                    EnableMainButtons();

                }
                else
                {
                    ActiveTurn(Player.Moves[0]);
                }
                

                if (Enemy1.CurrentVigor > 0 && Player.CurrentVigor > 0)
                {
                    EnableMainButtons();
                }
            };
            Move2.Click += (s, args) =>
            {
                Display_Panel.Controls.Clear();
                if (Player.CurrentMana < Player.Moves[1].ManaCost)
                {
                    battleLog += Environment.NewLine + Environment.NewLine + "Not Enough Mana";
                    EnableMainButtons();
                }
                else
                {
                    ActiveTurn(Player.Moves[1]);
                }

                if (Enemy1.CurrentVigor > 0 && Player.CurrentVigor > 0)
                {
                    EnableMainButtons();
                }
            };
            Move3.Click += (s, args) =>
            {
                Display_Panel.Controls.Clear();
                if (Player.CurrentMana < Player.Moves[2].ManaCost)
                {
                    battleLog += Environment.NewLine + Environment.NewLine + "Not Enough Mana";
                    EnableMainButtons();
                }
                else
                {
                    ActiveTurn(Player.Moves[2]);
                }

                if (Enemy1.CurrentVigor > 0 && Player.CurrentVigor > 0)
                {
                    EnableMainButtons();
                }
            };
            Move4.Click += (s, args) =>
            {
                Display_Panel.Controls.Clear();
                if (Player.CurrentMana < Player.Moves[3].ManaCost)
                {
                    battleLog += Environment.NewLine + Environment.NewLine + "Not Enough Mana";
                    EnableMainButtons();
                }
                ActiveTurn(Player.Moves[3]);

                if (Enemy1.CurrentVigor > 0 && Player.CurrentVigor > 0)
                {
                    EnableMainButtons();
                }
            };



        }

        private void Act_Button_Click(object sender, EventArgs e)
        {
            Combat_Engine combat_Engine = new Combat_Engine();
            DisableButtons();
            Button Move1 = new Button();
            Button Move2 = new Button();
            Button Move3 = new Button();

            int CurrentX = Move1.Location.X;
            int CurrentY = Move1.Location.Y;
            int MovesMade = 0;

            Move1.Size = new Size(120, 40);
            Move1.Text = "Guard";
            Move1.MouseHover += (s, args) =>
            {
                BattleLog.Text = $"Move: {Move1.Text}\r\n" + "Description: Temporarily increase defence for a turn to block incoming attack.";
            };
            Move1.MouseLeave += (s, args) =>
            {
                BattleLog.Text = battleLog;
            };
            Display_Panel.Controls.Add(Move1);

            MovesMade++;

            Move2.Size = new Size(120, 40);
            Move2.Text = "Focus";
            Move2.MouseHover += (s, args) =>
            {
                BattleLog.Text = $"Move: {Move2.Text}\r\n" + "Description: Temporarily increase strength and mana for a turn to boost next attack.";
            };
            Move2.MouseLeave += (s, args) =>
            {
                BattleLog.Text = battleLog;
            };
            Display_Panel.Controls.Add(Move2);

            MovesMade++;

            Move3.Size = new Size(120, 40);
            Move3.Text = "Inspect";
            Move3.MouseHover += (s, args) =>
            {
                BattleLog.Text = $"Move: {Move3.Text}\r\n" + "Description: Analyze the enemy description to gain insight into their weaknesses. \r\n WARNING - THIS IS JUST FLAVOUR TEXT AND HAS NO COMBAT EFFECT";
            };
            Move3.MouseLeave += (s, args) =>
            {
                BattleLog.Text = battleLog;
            };
            Display_Panel.Controls.Add(Move3);

            Move2.Location = new Point(CurrentX, CurrentY + 40);
            Move3.Location = new Point(CurrentX, CurrentY + 80);

            MovesMade++;

            Move1.Click += (s, args) =>
            {
                battleLog = Environment.NewLine + Environment.NewLine + Player.Name + " is guarding!" + Environment.NewLine + "Defence Increased for one turn!";
                Player.Endurance += 10; 
                combat_Engine.ExcecuteEnemyTurn(Enemy1, Player);
                battleLog += Environment.NewLine + "" + Enemy1.Name + " attacked while " + Player.Name + " was stationary and dealt " + Enemy1.LastDamageDealt + " damage to " + Player.Name + "!";
                Display_Panel.Controls.Clear();
                BattleLog.Text = battleLog;
                if (Player.CurrentVigor < 0)
                {
                    GAMEOVER();
                }
                else
                {
                    EnableMainButtons();
                }


                
                Player.Endurance -= 10;
                
            };
            Move2.Click += (s, args) =>
            {
                battleLog = Environment.NewLine + Environment.NewLine + Player.Name + " is focusing!" + Environment.NewLine + "Strength and Mana Increased!";
                Player.Strength += 5;
                Player.CurrentMana += 25;
                combat_Engine.ExcecuteEnemyTurn(Enemy1, Player);
                battleLog += Environment.NewLine + "" + Enemy1.Name + " attacked while " + Player.Name + " was stationary and dealt " + Enemy1.LastDamageDealt + " damage to " + Player.Name + "!";
                Display_Panel.Controls.Clear();
                if (Player.CurrentVigor < 0)
                {
                    GAMEOVER();
                }
                else
                {
                    EnableMainButtons();
                }
                
            };
            Move3.Click += (s, args) =>
            {
                BattleLog.Text += Environment.NewLine + Environment.NewLine + Player.Name + " is inspecting!" + Environment.NewLine + "Analyzing enemy!";
                BattleLog.Text += Environment.NewLine + Enemy1.Name + " Description: " + Enemy1.Description;
                combat_Engine.ExcecuteEnemyTurn(Enemy1, Player);
                BattleLog.Text += Environment.NewLine + "" + Enemy1.Name + " attacked while " + Player.Name + " was stationary and dealt " + Enemy1.LastDamageDealt + " damage to " + Player.Name + "!";
                Display_Panel.Controls.Clear();
                if (Player.CurrentVigor < 0)
                {
                    GAMEOVER();
                }
                else
                {
                    EnableMainButtons();
                }
                
            };

        }

        private void DisableButtons()
        {
            Combat_Button.Visible = false;
            Magic_Button.Visible = false;
            Items_Button.Visible = false;
            Act_Button.Visible = false;
            Combat_Button.Enabled = false;
            Magic_Button.Enabled = false;
            Items_Button.Enabled = false;
            Act_Button.Enabled = false;
        }
        private void EnableMainButtons()
        {
            if (Enemy1.CurrentVigor > 0 && Player.CurrentVigor > 0)
            {
                Combat_Button.Visible = true;
                Magic_Button.Visible = true;
                Items_Button.Visible = true;
                Act_Button.Visible = true;
                Combat_Button.Enabled = true;
                Magic_Button.Enabled = true;
                Items_Button.Enabled = true;
                Act_Button.Enabled = true;
            }
            
        }
        private void HP_Label_Change(Character character)
        {

            int count = character.CurrentVigor / 8;
            int count2 = character  .Vigor / 8;

            if (count > count2)
            {
                count = count2;
            }
            if (count2 < 1)
            {
                count2 = 0;
            }
            if (count < 0)
            {
                count = 0;
            }
            if (character == Enemy1)
            {
                EnemyHP_Label.Text = "Enemy HP: [ " + ("#".PadLeft(count, '#'));
                EnemyHP_Label.Text += ("-".PadLeft(count2 - count, '-')) + " ]";
            }
            if (character == Player)
            {
                Player_HP_Label.Text = $"Player HP: [" + ("#").PadLeft(count, '#');
                Player_HP_Label.Text += ("-").PadLeft(count2 - count, '-') + " ]";
            }


        }

        private void MP_Label_Change(Character character)
        {
            int count = character.CurrentMana / 8;
            int count2 = character.StartingMana / 8;
            if (count > count2)
            {
                count = count2;
            }
            if (count2 < 1)
            {
                count2 = 5;
            }
            if (count < 0)
            {
                count = 5;
            }
           
            
                Player_MP_Label.Text = $"Player MP: [" + ("#").PadLeft(count, '#');
                Player_MP_Label.Text += ("-").PadLeft(count2 - count, '-') + " ]";
            
            
        }
        public void FindEnemyWeakness(Enemy enemy)
        {
            enemy.weaknesses = string.Empty;

            for (int x = 0; x < enemy.TypeResistance.Count; x++)
            {
                enemy.weaknesses = string.Join(", ", enemy.TypeResistance.Where(pleb => pleb.Value > 1.0).Select(pleb => pleb.Key.ToString()));
            }
        }
        public void MoveDescription(Button button, Move move)
        {
            button.MouseHover += (s, args) =>
            {
                BattleLog.Text = $"Move: {move.Name}\r\n" + $"Description: {move.Description}";
            };
            button.MouseLeave += (s, args) =>
            {
                BattleLog.Text = battleLog;
            };
        }
        public void GAMEOVER()
        {
            BattleLog.Text += "\r\nGame Over!";
            DisableButtons();
            

            Button ENDRUN = new Button();
            ENDRUN.Size = new Size(120, 40);
            ENDRUN.Text = "End Run";
            Display_Panel.Controls.Add(ENDRUN);
            ENDRUN.Location = new Point(0, 0);
            ENDRUN.Visible = true;
            ENDRUN.BringToFront();
            ENDRUN.Click += (s, args) =>
            {
                RunDisplay runDisplayForm = new RunDisplay(wavesManager.CurrentWave, wavesManager.TurnsSurvived, wavesManager.EnemiesDefeated, wavesManager.CurrentEnemy);
                this.Close();
                runDisplayForm.Show();
            };
        }
        

    }
}
