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







            if (Player.CurrentMana < SelectedMove.ManaCost)
            {

                BattleLog.Text = "Not Enough Mana!";
                EnemyHP_Label_Change();
                return;
            }

            Combat_Engine combat_Engine = new Combat_Engine();

            combat_Engine.TurnOrder(Enemy1, Player, SelectedMove);

            battleLog = $"Battle Log:\r\n" + $"{Enemy1.Name} HP: {Enemy1.CurrentVigor}\r\n" + $"{Player.Name} HP: {Player.CurrentVigor} and MP: {Player.CurrentMana} \r\n \r\n" + $"{Enemy1.Name} dealt {Enemy1.LastDamageDealt} damage to {Player.Name}\r\n" + $"{Player.Name} dealt {Player.LastDamageDealt} damage to {Enemy1.Name}";

            BattleLog.Text = battleLog;
            EnemyHP_Label_Change();
            EnemyMP_Label_Change();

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
                    TurnNum = 1;

                    wavesManager.CurrentWave = CurrentWave;

                    EnemyName_Label.Text = "Enemy: " + Enemy1.Name;
                    battleLog = $"Battle Log:\r\n" + $"{Enemy1.Name} HP: {Enemy1.CurrentVigor}\r\n" + $"{Player.Name} HP: {Player.CurrentVigor}";

                    if (Enemies != null && Enemies.Count > 0)
                    {



                        Enemy1 = wavesManager.SelectEnemyForWave();
                        EnemyName_Label.Text = "Enemy: " + Enemy1.Name;

                        BattleLog.Text = battleLog = $"Battle Log:\r\n" +
                $"{Enemy1.Name} HP: {Enemy1.CurrentVigor}\r\n" +
                $"{Player.Name} HP: {Player.CurrentVigor} and MP: {Player.CurrentMana}";

                        BattleLog.Text = battleLog;

                        EnemyHP_Label_Change();
                        EnemyMP_Label_Change();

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
                EnemyName_Label.Text += " " + Enemy1.Name;

                BattleLog.Text = battleLog = $"Battle Log:\r\n" +
        $"{Enemy1.Name} HP: {Enemy1.CurrentVigor}\r\n" +
        $"{Player.Name} HP: {Player.CurrentVigor} and MP: {Player.CurrentMana}";
                EnemyHP_Label_Change();
                EnemyMP_Label_Change();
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

                MovesMade++;
            }
            if (Player.Moves[1].MoveType == MoveType.Physical)
            {

                Move2.Size = new Size(120, 40);
                Move2.Text = Player.Moves[1].Name;
                Display_Panel.Controls.Add(Move2);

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

                MovesMade++;
            }
            if (Player.Moves[1].MoveType == MoveType.OffensiveMagic || Player.Moves[1].MoveType == MoveType.SupportiveMagic)
            {

                Move2.Size = new Size(120, 40);
                Move2.Text = Player.Moves[1].Name;
                Display_Panel.Controls.Add(Move2);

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
            Display_Panel.Controls.Add(Move1);

            MovesMade++;

            Move2.Size = new Size(120, 40);
            Move2.Text = "Focus";
            Display_Panel.Controls.Add(Move2);

            MovesMade++;

            Move3.Size = new Size(120, 40);
            Move3.Text = "Inspect";
            Display_Panel.Controls.Add(Move3);

            Move2.Location = new Point(CurrentX, CurrentY + 40);
            Move3.Location = new Point(CurrentX, CurrentY + 80);

            MovesMade++;

            Move1.Click += (s, args) =>
            {
                BattleLog.Text = Environment.NewLine + Environment.NewLine + Player.Name + " is guarding!" + Environment.NewLine + "Defence Increased for one turn!";
                Player.Endurance += 10; // Increase endurance temporarily
                combat_Engine.ExcecuteTurn(Enemy1, Player);
                Display_Panel.Controls.Clear();
                EnableMainButtons();
                Player.Endurance -= 10; // Reset endurance
            };
            Move2.Click += (s, args) =>
            {
                BattleLog.Text = Environment.NewLine + Environment.NewLine + Player.Name + " is focusing!" + Environment.NewLine + "Strength and Mana Increased!";
                Player.Strength += 5;
                Player.CurrentMana += 25;
                combat_Engine.ExcecuteTurn(Enemy1, Player);
                BattleLog.Text +=  battleLog;
                Display_Panel.Controls.Clear();
                EnableMainButtons();
            };
            Move3.Click += (s, args) =>
            {
                BattleLog.Text += Environment.NewLine + Environment.NewLine + Player.Name + " is inspecting!" + Environment.NewLine + "Analyzing enemy!";
                BattleLog.Text += Environment.NewLine + Enemy1.Name + " Description: " + Enemy1.Description;
                combat_Engine.ExcecuteTurn(Enemy1, Player);

                Display_Panel.Controls.Clear();
                EnableMainButtons();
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
        private void EnemyHP_Label_Change()
        {

            int count = Enemy1.CurrentVigor / 10;
            int count2 = Enemy1.Vigor / 10;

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
            EnemyHP_Label.Text = "Enemy HP: [ " + ("#".PadLeft(count, '#'));
            EnemyHP_Label.Text += ("-".PadLeft(count2 - count, '-')) + " ]";


        }

        private void EnemyMP_Label_Change()
        {
            int count = Enemy1.CurrentMana / 2;
            int count2 = Enemy1.StartingMana / 2;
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
            EnemyMP_Label.Text = "Enemy MP: [ " + ("#".PadLeft(count, '#'));
            EnemyMP_Label.Text += ("-".PadLeft(count2 - count, '-')) + " ]";
        }

        private void Floor_Label_Click(object sender, EventArgs e)
        {

        }
    }
}
