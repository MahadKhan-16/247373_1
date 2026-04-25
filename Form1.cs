using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TicTacToe
{
    public partial class Form1 : Form
    {
        // true = Player 1's turn, false = Player 2's turn
        bool turn = true;
        int turn_count = 0;
        public Form1()
        {
            InitializeComponent();
        }


        private void btn1_Click(object sender, EventArgs e)
        {
            Button b = (Button)sender;

            if (b.Text == "X" || b.Text == "O")
            {
                return;
            }

            if (turn)
            {
                b.Text = "X";
                b.ForeColor = Color.Cyan;
            }
            else
            {
                b.Text = "O";
                b.ForeColor = Color.Magenta;
            }

            turn = !turn; // switch turn AFTER move
            turn_count++;

            // update label AFTER switching turn
            if (turn)
            {
                label2.Text = "Turn: Player 1";
            }
            else
            {
                label2.Text = "Turn: Player 2";
            }
            CheckForWinner();
        }
        private void CheckForWinner()
        {
            bool winner = false;

            // Horizontal Checks
            if ((btn1.Text == btn2.Text && btn2.Text == btn3.Text) && (btn1.Text != ""))
            {
                winner = true;
            }
            else if ((btn4.Text == btn5.Text && btn5.Text == btn6.Text) && (btn4.Text != ""))
            {
                winner = true;
            }
            else if ((btn7.Text == btn8.Text && btn8.Text == btn9.Text) && (btn7.Text != ""))
            {
                winner = true;
            }
            // Vertical Checks
            else if ((btn1.Text == btn4.Text && btn4.Text == btn7.Text) && (btn1.Text != ""))
            {
                winner = true;
            }
            else if ((btn2.Text == btn5.Text && btn5.Text == btn8.Text) && (btn2.Text != ""))
            {
                winner = true;
            }
            else if ((btn3.Text == btn6.Text && btn6.Text == btn9.Text) && (btn3.Text != ""))
            {
                winner = true;
            }
            // Diagonal Checks
            else if ((btn1.Text == btn5.Text && btn5.Text == btn9.Text) && (btn1.Text != ""))
            {
                winner = true;
            }
            else if ((btn3.Text == btn5.Text && btn5.Text == btn7.Text) && (btn3.Text != ""))
            {
                winner = true;
            }
            if (winner)
            {
                // Because the turn was Already toggled in the click event, 
                // the winner is actually the Opposite of the current 'turn' variable.
                string playerWhoWon = (!turn) ? "X" : "O";
                MessageBox.Show("Congratulations! Player " + playerWhoWon + " wins!", "Game Over");
                ResetGame();
            }
            else if (turn_count == 9)
            {
                MessageBox.Show("It's a draw!", "Game Over");
                ResetGame();
            }
        }

        private void ResetGame()
        {
            turn = true;
            turn_count = 0;
            label2.Text = "Turn: Player 1"; // Reset the label text

            // Clear all buttons
            btn1.Text = btn2.Text = btn3.Text = btn4.Text = btn5.Text =
            btn6.Text = btn7.Text = btn8.Text = btn9.Text = "";
        }
    }
}
