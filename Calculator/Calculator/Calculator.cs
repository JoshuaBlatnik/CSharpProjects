using System;
using System.Windows.Forms;

namespace CalculatorApp
{
    public partial class CalculatorForm : Form
    {
        // Variables to store numbers and result
        private double result;
        private double firstNumber;
        private double secondNumber;
        private int operationCount = 0;

        // UI components
        private TextBox txtFirstNumber;
        private TextBox txtSecondNumber;
        private Button btnAdd;
        private Button btnSubtract;
        private Button btnMultiply;
        private Button btnDivide;
        private Label lblResult;

        public CalculatorForm()
        {
            InitializeComponent(); // Sets up the form
            this.Load += CalculatorForm_Load;
        }
        static void Main()
        {
            // Starts the application
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new CalculatorForm());
        }

        private void InitializeComponent()
        {
            // Creates UI components
            this.txtFirstNumber = new TextBox();
            this.txtSecondNumber = new TextBox();
            this.btnAdd = new Button();
            this.btnSubtract = new Button();
            this.btnMultiply = new Button();
            this.btnDivide = new Button();
            this.lblResult = new Label();
            this.SuspendLayout();

            // First input number
            this.txtFirstNumber.Location = new System.Drawing.Point(20, 20);
            this.txtFirstNumber.Name = "txtFirstNumber";
            this.txtFirstNumber.Size = new System.Drawing.Size(100, 20);

            // Second input number
            this.txtSecondNumber.Location = new System.Drawing.Point(150, 20);
            this.txtSecondNumber.Name = "txtSecondNumber";
            this.txtSecondNumber.Size = new System.Drawing.Size(100, 20);

            // Add button
            this.btnAdd.Location = new System.Drawing.Point(20, 60);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(50, 30);
            this.btnAdd.Text = "+";
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

            // Subtract button
            this.btnSubtract.Location = new System.Drawing.Point(80, 60);
            this.btnSubtract.Name = "btnSubtract";
            this.btnSubtract.Size = new System.Drawing.Size(50, 30);
            this.btnSubtract.Text = "-";
            this.btnSubtract.Click += new System.EventHandler(this.btnSubtract_Click);

            // Multiply button
            this.btnMultiply.Location = new System.Drawing.Point(140, 60);
            this.btnMultiply.Name = "btnMultiply";
            this.btnMultiply.Size = new System.Drawing.Size(50, 30);
            this.btnMultiply.Text = "x";
            this.btnMultiply.Click += new System.EventHandler(this.btnMultiply_Click);

            // Divide button
            this.btnDivide.Location = new System.Drawing.Point(200, 60);
            this.btnDivide.Name = "btnDivide";
            this.btnDivide.Size = new System.Drawing.Size(50, 30);
            this.btnDivide.Text = "÷";
            this.btnDivide.Click += new System.EventHandler(this.btnDivide_Click);

            // Displays result
            this.lblResult.Location = new System.Drawing.Point(20, 100);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new System.Drawing.Size(230, 30);

            // Sets up the form
            this.ClientSize = new System.Drawing.Size(280, 150);
            this.Controls.Add(this.txtFirstNumber);
            this.Controls.Add(this.txtSecondNumber);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnSubtract);
            this.Controls.Add(this.btnMultiply);
            this.Controls.Add(this.btnDivide);
            this.Controls.Add(this.lblResult);
            this.Name = "CalculatorForm";
            this.Text = "Simple Calculator";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void CalculatorForm_Load(object sender, EventArgs e)
        {
            // Customizes form properties
            this.Text = "Simple Calculator";
            this.BackColor = System.Drawing.Color.LightBlue;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
        }

        // Handles addition
        private void btnAdd_Click(object sender, EventArgs e)
        {
            firstNumber = Convert.ToDouble(txtFirstNumber.Text);
            secondNumber = Convert.ToDouble(txtSecondNumber.Text);
            result = firstNumber + secondNumber;
            operationCount++;
            lblResult.Text = "Result: " + result.ToString() + " | Ops: " + operationCount;
        }

        // Handles subtraction
        private void btnSubtract_Click(object sender, EventArgs e)
        {
            firstNumber = Convert.ToDouble(txtFirstNumber.Text);
            secondNumber = Convert.ToDouble(txtSecondNumber.Text);
            result = firstNumber - secondNumber;
            operationCount++;
            lblResult.Text = "Result: " + result.ToString() + " | Ops: " + operationCount;
        }

        // Handles multiplication
        private void btnMultiply_Click(object sender, EventArgs e)
        {
            firstNumber = Convert.ToDouble(txtFirstNumber.Text);
            secondNumber = Convert.ToDouble(txtSecondNumber.Text);
            result = firstNumber * secondNumber;
            operationCount++;
            lblResult.Text = "Result: " + result.ToString() + " | Ops: " + operationCount;
        }

        // Handles division
        private void btnDivide_Click(object sender, EventArgs e)
        {
            firstNumber = Convert.ToDouble(txtFirstNumber.Text);
            secondNumber = Convert.ToDouble(txtSecondNumber.Text);

            if (secondNumber != 0)
            {
                result = firstNumber / secondNumber;
                operationCount++;
                lblResult.Text = "Result: " + result.ToString() + " | Ops: " + operationCount;
            }
            else
            {
                lblResult.Text = "Error: Cannot divide by zero";
            }
        }
    }
}
