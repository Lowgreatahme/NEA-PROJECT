using GameCORE.Combat;
using System;
using System.Collections.Generic;
using System.Text;

namespace GameCORE.Characters
{
    public class Enemy : Character
    {
        public bool IsBoss { get; set; }
        public string weaknesses { get; set; }
        public string Description { get; set; }
    }
}

