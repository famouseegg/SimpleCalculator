using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace computer
{
    public partial class Form1 : Form
    {
        private double firstNumber = 0f;
        private double secondNumber = 0f;
        private Operator currentOperator;
        private LastKeyType lastKeyType;
        public Form1()
        {
            InitializeComponent();
            textNumber.Text = "0";
            currentOperator = Operator.None;
            lastKeyType = LastKeyType.None;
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
        enum LastKeyType
        {
            None,
            Number,
            Operator,
            Result
        }
        private void BtnNumberInput(string inputNumber)
        {

            switch (lastKeyType)
            {
                //如果前一個按鍵是等號鍵，則清除輸入框
                case LastKeyType.Result:
                    btnClear_Click(null, null);
                    textNumber.Text = inputNumber;
                    lastKeyType = LastKeyType.Number;
                    break;
                //如果前一個按鍵是運算符號鍵，會顯示前一個運算結果，並且輸入時會清除
                case LastKeyType.Operator:
                    textNumber.Text = inputNumber;
                    lastKeyType = LastKeyType.Number;
                    break;

                default:
                    if (textNumber.Text == "0")
                        textNumber.Text = inputNumber;
                    else
                        textNumber.Text += inputNumber;
                    break;
            }
        }

        private void SelectOperator(Operator inputOperator)
        {
            currentOperator = inputOperator;

            // 如果前一個按鍵是運算符號鍵，則只需更改運算符號
            if (lastKeyType == LastKeyType.Operator)
            {
                return;
            }
            // 連續運算符號按鈕時，先計算前一次的結果
            if (firstNumber != 0f)
            {
                firstNumber = SelectResultOperator(ResultOperator.Equal);
            }
            else
            {
                firstNumber = Convert.ToDouble(textNumber.Text);
            }
            lastKeyType = LastKeyType.Operator;


        }
        private double SelectResultOperator(ResultOperator resultOperator)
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
                case Operator.None:
                    Debug.WriteLine("No operator selected.");
                    return 0;


            }
            switch (resultOperator)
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
            lastKeyType = LastKeyType.Result;
            return finalResults;
        }

        // ----- Number Buttons -----

        private void btnZero_Click(object sender, EventArgs e)
        {
            BtnNumberInput("0");
        }

        private void btnOne_Click(object sender, EventArgs e)
        {
            BtnNumberInput("1");
        }

        private void btnTwo_Click(object sender, EventArgs e)
        {
            BtnNumberInput("2");
        }

        private void btnThree_Click(object sender, EventArgs e)
        {
            BtnNumberInput("3");
        }

        private void btnFour_Click(object sender, EventArgs e)
        {
            BtnNumberInput("4");
        }

        private void btnfive_Click(object sender, EventArgs e)
        {
            BtnNumberInput("5");
        }
        private void btnsix_Click(object sender, EventArgs e)
        {
            BtnNumberInput("6");
        }

        private void btnSeven_Click(object sender, EventArgs e)
        {
            BtnNumberInput("7");
        }

        private void btneight_Click(object sender, EventArgs e)
        {
            BtnNumberInput("8");
        }

        private void btnnine_Click(object sender, EventArgs e)
        {
            BtnNumberInput("9");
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
