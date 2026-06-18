using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HangmanVisual
{
    internal class ImageChanger
    {
        public int count{  get; set; }

        public string getImageName()
        {
            return "hangman" + count;
        }
    }
}
