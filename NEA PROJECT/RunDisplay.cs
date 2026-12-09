using GameCORE;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows;
using GameDATA;
using GameCORE.Characters;

namespace NEA_PROJECT
{
    public partial class RunDisplay : Form
    {
        public RunDisplay(int wave, int turnsSurvived, int enemiesDefeated, Enemy currentEnemy)
        {
            
            InitializeComponent();
            Run_Info_Display_Label.Text = $"Wave lost: {wave}\nTurns Survived: {turnsSurvived}\nEnemies Defeated: {enemiesDefeated}\nEnemy defeated by: {currentEnemy.Name}\nThe ashen veil falls over your eyes once more and darkness envelops....";
        }

        private void Run_Info_Display_Label_Click(object sender, EventArgs e)
        {

        }
    }
}
