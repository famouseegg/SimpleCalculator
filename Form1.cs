using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace computer
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            textNumber.Text = "0";
        }
        enum Operator
        {
            None,
            Add,
            Minus,
            Pluse,
            Divide
        }
        enum ResultOperator
        {
            None,
            Equal,
            Percent,
        }
        private double firstNumber=0f;
        private double secondNumber=0f;
        private Operator currentOperator = Operator.None;
        private bool wasPreviousKeyResult = false; // 用於追蹤前一個按鍵是否為等號鍵
        private void btnNumber_Click(string inputNumber)
        {
            if (wasPreviousKeyResult)
            {
                btnClear_Click(null, null);
                wasPreviousKeyResult = false;
            }
            if (textNumber.Text == "0")
                textNumber.Text = "";
            textNumber.Text += inputNumber;
        }
        private void SelectOperator(Operator inputOperator)
        {
            // 連續按下運算符號按鈕時，先計算前一次的結果
            if (firstNumber != 0f)
            {
                btnEqual_Click(null, null);
            }
            
            firstNumber = Convert.ToDouble(textNumber.Text);
            textNumber.Text = "0";
            currentOperator = inputOperator;
        }
        private void SelectResultOperator(ResultOperator resultOperator)
        {
            double finalResults = 0f;
            secondNumber = Convert.ToDouble(textNumber.Text);


            switch (currentOperator)
            {
                case Operator.Add:
                    finalResults = firstNumber + secondNumber;
                    break;
                case Operator.Minus:
                    finalResults = firstNumber - secondNumber;
                    break;
                case Operator.Pluse:
                    finalResults = firstNumber * secondNumber;
                    break;
                case Operator.Divide:
                    finalResults = firstNumber / secondNumber;
                    break;
            }
            switch(resultOperator)
            {
                case ResultOperator.Equal:
                    textNumber.Text = string.Format("{0:0.##########}", finalResults);
                    break;
                case ResultOperator.Percent:
                    textNumber.Text = string.Format("{0:P2}", finalResults);
                    break;
            }
            

            firstNumber = 0f;
            secondNumber = 0f;
            currentOperator = Operator.None;
            wasPreviousKeyResult = true;
        }

        // ----- Number Buttons -----

        private void btnZero_Click(object sender, EventArgs e)
        {
            btnNumber_Click("0");
        }

        private void btnOne_Click(object sender, EventArgs e)
        {
            btnNumber_Click("1");
        }

        private void btnTwo_Click(object sender, EventArgs e)
        {
            btnNumber_Click("2");
        }

        private void btnThree_Click(object sender, EventArgs e)
        {
            btnNumber_Click("3");
        }

        private void btnFour_Click(object sender, EventArgs e)
        {
            btnNumber_Click("4");
        }

        private void btnfive_Click(object sender, EventArgs e)
        {
            btnNumber_Click("5");
        }
        private void btnsix_Click(object sender, EventArgs e)
        {
            btnNumber_Click("6");
        }

        private void btnSeven_Click(object sender, EventArgs e)
        {
            btnNumber_Click("7");
        }

        private void btneight_Click(object sender, EventArgs e)
        {
            btnNumber_Click("8");
        }

        private void btnnine_Click(object sender, EventArgs e)
        {
            btnNumber_Click("9");
        }

        //  ----- Other Buttons -----
        private void btnAdd_Click(object sender, EventArgs e)
        {
            SelectOperator(Operator.Add);
        }

        private void btnMinus_Click(object sender, EventArgs e)
        {
            SelectOperator(Operator.Minus);
        }

        private void btnDivide_Click(object sender, EventArgs e)
        {
            SelectOperator(Operator.Divide);
        }

        private void btnPluse_Click(object sender, EventArgs e)
        {
            SelectOperator(Operator.Pluse);
        }
        private void btnPercent_Click(object sender, EventArgs e)
        {
            SelectResultOperator(ResultOperator.Percent);
        }
        private void btnEqual_Click(object sender, EventArgs e)
        {
            SelectResultOperator(ResultOperator.Equal);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            textNumber.Text = "0";
            firstNumber = 0f;
            secondNumber = 0f;
            currentOperator = Operator.None;
        }

        private void btnDots_Click(object sender, EventArgs e)
        {
            // 確認輸入文字框中完全沒有小數點
            if (textNumber.Text.IndexOf(".") == -1)
                textNumber.Text = textNumber.Text + ".";
        }

        private void btnBackspace_Click(object sender, EventArgs e)
        {
            if (textNumber.Text.Length == 1)
                textNumber.Text = "0";
            else
                textNumber.Text = textNumber.Text.Substring(0, textNumber.Text.Length - 1);
        }
    }
}
