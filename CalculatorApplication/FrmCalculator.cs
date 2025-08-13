using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static CalculatorApplication.CalculatorClass;

namespace CalculatorApplication
{
  
    public partial class FrmCalculator : Form
    {
        private CalculatorClass cal = new CalculatorClass();
        public FrmCalculator()
        {
            InitializeComponent();
            cbOperator.Items.Add("+");
            cbOperator.Items.Add("-");
            cbOperator.Items.Add("*");
            cbOperator.Items.Add("/");
            cbOperator.SelectedIndex = 0;
        }
       
   

       
        
       
        
        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void FrmCalculator_Load(object sender, EventArgs e)
        {

        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                double num1 = Convert.ToDouble(txtBoxInput1.Text);
                double num2 = Convert.ToDouble(txtBoxInput2.Text);
                double? result = null;

                string selectedOperator = cbOperator.SelectedItem.ToString();
                switch (selectedOperator)
                {
                    case "+":

                        cal.CalculateEvent += new Formula<double>(cal.GetSum);
                        result = cal.ExecuteCalculation(num1, num2);

                        cal.CalculateEvent -= new Formula<double>(cal.GetSum);
                        break;
                    case "-":

                        cal.CalculateEvent += new Formula<double>(cal.GetDifference);
                        result = cal.ExecuteCalculation(num1, num2);
                        cal.CalculateEvent -= new Formula<double>(cal.GetDifference);
                        break;
                    case "*":

                        cal.CalculateEvent += new Formula<double>(cal.GetProduct);
                        result = cal.ExecuteCalculation(num1, num2);
                        cal.CalculateEvent -= new Formula<double>(cal.GetProduct);
                        break;
                    case "/":

                        cal.CalculateEvent += new Formula<double>(cal.GetQuotient);
                        result = cal.ExecuteCalculation(num1, num2);
                        cal.CalculateEvent -= new Formula<double>(cal.GetQuotient);
                        break;
                    default:
                        lblDisplayTotal.Text = "Invalid operator.";
                        return;
                }


                if (result.HasValue)
                {
                    lblDisplayTotal.Text = result.Value.ToString();
                }
                else
                {
                    lblDisplayTotal.Text = "Error";
                }
            }
            catch (FormatException)
            {
                lblDisplayTotal.Text = "Invalid input. Please enter numbers.";
            }
            catch (Exception ex)
            {
                lblDisplayTotal.Text = "An error occurred: " + ex.Message;
            }
        }

    }
}

