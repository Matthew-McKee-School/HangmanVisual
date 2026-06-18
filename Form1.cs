using System;
using System.CodeDom;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;
using System.Text.Json;
using System.IO;

namespace HangmanVisual
{
    public partial class Form1 : Form
    {
        Player playerOne;
        Player playerTwo;
        string word_to_be_guessed = "";
        char[] result;
        int incorrect_guesses = 0;
        int turn = 1;       
        public Form1()
        {
            InitializeComponent();
            MessageBox.Show("Hello, I chose to make a hangman game because its a classic that I find joy in playing. It also made sense to me for this assignment because of how expandable it was to fit the various requirments (for example being able to add the win/losses feature with minimal changes to the rest of the code.");
            MessageBox.Show("Instructions:\n1. Input both names (or leave it blank to remain mysterious)\n2. Confirm the names\n3. Have the correct player (pop up will tell you who) input a word\n4. Confirm the word\n5. Other player now guesses letters until they either guess the word or lose\n6. Repeat steps 3-5 until you're hangman needs have been met");
            MessageBox.Show("Start by entering your names.");
        }

        private void guessTBX_TextChanged(object sender, EventArgs e)
        {
            bool letter_found = false;
            if (guessTBX.Text.Length <= 0)
            {
                return;
            }
            char guessed_letter = char.Parse(guessTBX.Text);
            guessed_letter = char.ToLower(guessed_letter);
            guessTBX.Text = "";
            for (int iteration = 0; iteration < word_to_be_guessed.Length; iteration++) {
                if (guessed_letter == word_to_be_guessed[iteration])
                {
                    result[iteration] = word_to_be_guessed[iteration];
                    letter_found = true;
                }
            }
            OutputLBL.Text = new string(result);
            if (letter_found == false){
                incorrect_guesses++;
                string image_name = "hangman" + incorrect_guesses;
                ImageChanger image = new ImageChanger();  
                image.count = incorrect_guesses;
                HangManStatusPBX.Image = (Image)Properties.Resources.ResourceManager.GetObject(image.getImageName());
                if (incorrect_guesses == 7)
                {
                    MessageBox.Show("You Lose! The word was: " + word_to_be_guessed);
                    if (turn == 1)
                    {
                        playerTwo.playerLose();
                        turn++;
                        updateScores();
                    }
                    else
                    {
                        playerOne.playerLose();
                        turn--;
                        updateScores();
                    }
                }
            }
            if (OutputLBL.Text == word_to_be_guessed)
            {
                MessageBox.Show("You Win!");
                if (turn == 1)
                {
                    playerTwo.playerWin();
                    turn++;
                    updateScores();
                }
                else
                {
                    playerOne.playerWin();
                    turn--;
                    updateScores();
                }
            }
        }

        private void InputTBX_TextChanged(object sender, EventArgs e)
        {
            if (InputTBX.Text.Length == 0)
            {
                return;
            }

            word_to_be_guessed = InputTBX.Text.ToLower();
            if (word_to_be_guessed.Contains(" "))
            {
                MessageBox.Show("IT SAYS INPUT THE WORD NOT INPUT THE ENTIRE DICTIONARY!!! ONLY ONE WORD ALLOWED!!!");
            }

            result = new char[word_to_be_guessed.Length];
            for (int word_length_iteration = 0; word_length_iteration < word_to_be_guessed.Length; word_length_iteration++)
            {
                result[word_length_iteration] = '_';
            }
            OutputLBL.Text = new string(result);
        }

        private void ConfirmBTN_Click(object sender, EventArgs e)
        {
            InputTBX.Text = "";
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void playerOneNameTBX_TextChanged(object sender, EventArgs e)
        {
            playerOne = new Player(playerOneNameTBX.Text);
        }

        private void playerTwoNameTBX_TextChanged(object sender, EventArgs e)
        {
            playerTwo = new Player(playerTwoNameTBX.Text);
        }

        private void confirmNamesBTN_Click(object sender, EventArgs e)
        {
            if (playerOneNameTBX.Text.Length == 0)
            {
                MessageBox.Show("Very mysterious.");
                playerOne = new Player();
                playerOneNameTBX.Text = playerOne.Name;
            }
            if (playerTwoNameTBX.Text.Length == 0)
            {
                MessageBox.Show("Very mysterious.");
                playerTwo = new Player();
                playerTwoNameTBX.Text = playerTwo.Name;
            }
            if (turn == 1)
            {
                MessageBox.Show("It is " + playerOneNameTBX.Text + "'s turn to input a word and " + playerTwoNameTBX.Text + "'s turn to guess.");
            }
            else
            {
                MessageBox.Show("It is " + playerTwoNameTBX.Text + "'s turn to input a word and " + playerOneNameTBX.Text + "'s turn to guess.");
            }
        }

        public void updateScores()
        {
            playerOneWinsLBL.Text = "Wins: " + playerOne.Wins.ToString();
            playerTwoWins.Text = "Wins: " + playerTwo.Wins.ToString();
            playerOneLossesLBL.Text = "Losses: " + playerOne.Losses.ToString();
            PlayerTwoLosses.Text = "Losses: " + playerTwo.Losses.ToString();
            incorrect_guesses = 0;
            word_to_be_guessed = "";
            OutputLBL.Text = "";
            HangManStatusPBX.Image = HangmanVisual.Properties.Resources.hangman0;
            if (turn == 1)
            {
                MessageBox.Show("It is " + playerOneNameTBX.Text + "'s turn to input a word and " + playerTwoNameTBX.Text + "'s turn to guess.");
            }
            else
            {
                MessageBox.Show("It is " + playerTwoNameTBX.Text + "'s turn to input a word and " + playerOneNameTBX.Text + "'s turn to guess.");
            }
        }

        private void savePlayerBTN_Click(object sender, EventArgs e)
        {
            string json = JsonSerializer.Serialize(playerOne);
            File.WriteAllText("object.json", json);
        }

        private void loadPlayerBTN_Click(object sender, EventArgs e)
        {
            string json = File.ReadAllText("object.json");
            playerOne = JsonSerializer.Deserialize<Player>(json);
            MessageBox.Show("Confirmation.\nPlayer one name: " + playerOne.Name);
        }
    }
}
