using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp1.Properties;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WindowsFormsApp1
{
    public partial class Calculator : Form
    {
        public Calculator()
        {
            InitializeComponent();
        }

        private bool IsNotSign()
        {
            return (textBox1.Text[textBox1.Text.Length - 1] != '-' && textBox1.Text[textBox1.Text.Length - 1] != '+' && textBox1.Text[textBox1.Text.Length - 1] != '*' && textBox1.Text[textBox1.Text.Length - 1] != '/');
        }
        private void EditTextBox(string Operation)
        {
            if(!IsNotSign())
                textBox1.Text = textBox1.Text.Substring(0, textBox1.Text.Length - 1) + Operation;
            else
            {
                if(Status == enNeOrPos.Positive) 
                    textBox1.Text = textBox1.Text.Substring(0, textBox1.Text.Length - (Operation.Length - 1)) + Operation;
                else textBox1.Text = textBox1.Text.Substring(0, textBox1.Text.Length - Operation.Length - 1) + Operation;
            }
        }
        private void AddSignToTextBox(string Sign)
        {
            if(textBox1.Text != "" && !IsNotSign())
                EditTextBox(Sign);
            else if(textBox1.Text != "")
                textBox1.Text += Sign;
        }
        //private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        //{
        //    if (char.IsDigit(e.KeyChar))
        //        {e.Handled = false; btnNeOrPos.Enabled = true; }
        //    else if ("*./-+".Contains(e.KeyChar))
        //    {
        //        if (!IsNotSign()) e.Handled = true;
        //        else e.Handled = false;
        //        Status = enNeOrPos.Negative;
        //    }
        //    else e.Handled = true;
        //    if (e.KeyChar == (char)Keys.Back && textBox1.Text != "0") e.Handled = false;
        //    if(textBox1.Text == "0")
        //        Status = enNeOrPos.Negative;
        //}

        private void btnRelational_Click(object sender, EventArgs e)
        {
            AddSignToTextBox(((System.Windows.Forms.Button)sender).Text);
            X = float.Parse(currentNumber);
            O = ((System.Windows.Forms.Button)sender).Text;
            currentNumber = "";
            btnNeOrPos.Enabled = false;
            Status = enNeOrPos.Negative;
        }
        private void AddNumberToTextNumber(string number)
        {
            textBox1.Text += number;
        }
        private void btnNumberClick_Click(object sender, EventArgs e)
        {
            if(EqualBtnClick)
            {
                currentNumber = "";
                textBox1.Text = "0";
                Status = enNeOrPos.Negative;
                EqualBtnClick = false;
            }
            if (textBox1.Text == "0") textBox1.Text = "";
            AddNumberToTextNumber(((System.Windows.Forms.Button)sender).Text);
            currentNumber += ((System.Windows.Forms.Button)sender).Text;
            btnNeOrPos.Enabled = true;
        }
        private void RemoveLastChar()
        {
            textBox1.Text = textBox1.Text.Substring(0, textBox1.Text.Length - 1);
            currentNumber = currentNumber.Substring(0, currentNumber.Length - 1);
        }
        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (textBox1.Text != "") RemoveLastChar();
            if (textBox1.Text == "" ) { textBox1.Text = "0"; btnNeOrPos.Enabled = false; Status = enNeOrPos.Negative; }
            if (!IsNotSign()) { btnNeOrPos.Enabled = false; Status = enNeOrPos.Negative; currentNumber = X.ToString(); }
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            textBox1.Text = "0";
            btnNeOrPos.Enabled = false;
        }
        enum enNeOrPos { Negative = 1, Positive };
        private enNeOrPos Status = enNeOrPos.Negative;
        private float sum = 0;
        private string currentNumber = "";
        private float X = 0, Y = 0;
        private string O = "";
        private bool isDivideByZero = false, EqualBtnClick = false;
        private float Result(float X, float Y, string Op)
        {
            switch(Op)
            {
                case "-":
                    return X - Y;
                case "+":
                    return X + Y;
                case "*":
                    return X * Y;
                case "/":
                    if (Y == 0) { isDivideByZero = true; return 0; }
                    else return X / Y;
                default:
                    return 0;
            }
        }
        private void btnEqual_Click(object sender, EventArgs e)
        {
            Y = float.Parse(currentNumber);
            float res = Result(X, Y, O);
            if (isDivideByZero) {textBox1.Text = "Can not divide by zero!"; isDivideByZero = false; }
            else textBox1.Text = res.ToString();
            EqualBtnClick = true;
        }

        private void btnDot_Click(object sender, EventArgs e)
        {
            currentNumber += ".";
            textBox1.Text += ".";
        }

        private void btnC_Click(object sender, EventArgs e) 
        {
            textBox1.Text = "0";
            currentNumber = "";
            btnNeOrPos.Enabled = false;
            Status = enNeOrPos.Negative;
        }

        private void btnNeOrPos_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "0") Status = enNeOrPos.Negative;
            if (Status == enNeOrPos.Negative) {currentNumber = "-" + currentNumber; Status = enNeOrPos.Positive; }
            else {currentNumber = currentNumber.Substring(1, currentNumber.Length - 1); Status = enNeOrPos.Negative; }
            EditTextBox(currentNumber);
        }
    }
}

