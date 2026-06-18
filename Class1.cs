using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HangmanVisual
{
    internal class Player
    {
        private string name;
        private int wins;
        private int losses;

        public string Name
        {
            get { return name; }
            set
            {
                if (value.Length == 0)
                {
                    MessageBox.Show("Very mysterious.");
                    name = "Mysterious guy";
                }
                else
                {
                    name = value;
                }
            }
        }

        public int Wins { get; private set; }
        public int Losses { get; private set; }
        public Player()
        {
            Name = "Mysterious guy";
            Wins = 0;
            Losses = 0;
        }
        public Player(string initialName)
        {
            name = initialName;
            wins = 0;
            losses = 0;
        }

        public void playerLose()
        {
            Losses++;
        }

        public void playerWin()
        {
            Wins++;
        }

    }
}
