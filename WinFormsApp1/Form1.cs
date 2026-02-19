

using static System.Net.Mime.MediaTypeNames;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {

        private double first_num;
        private string action;

        public Form1()
        {
            InitializeComponent();
        }

        private void num_click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            if (this.okno.Text == "0")
            {
                this.okno.Text = button.Text;
            }
            else
            {
                this.okno.Text = this.okno.Text + button.Text;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void plus_Click(object sender, EventArgs e)
        {
            math_action("+");
        }

        private void minus_Click(object sender, EventArgs e)
        {
            math_action("-");
        }

        private void mnoj_Click(object sender, EventArgs e)
        {
            math_action("*");
        }

        private void delen_Click(object sender, EventArgs e)
        {
            math_action("/");
        }

        private void stepen_Click(object sender, EventArgs e)
        {
            math_action("^");
        }

        private void b_g1_Click(object sender, EventArgs e)
        {
            math_action("grad(1)");
        }

        private void b_g2_Click(object sender, EventArgs e)
        {
            math_action("grad(2)");
        }

        private void b_len_Click(object sender, EventArgs e)
        {
            math_action("lenght");
        }

        private void math_action(string action)
        {
            this.first_num = Convert.ToDouble(this.okno.Text);
            this.action = action;
            this.okno.Text = "0";
        }

        private void ravno_click(object sender, EventArgs e)
        {
            if (action == " ")
                return;
            double second = Convert.ToDouble(this.okno.Text);
            double res = 0;

            switch (this.action)
            {
                case "+": res = this.first_num + second; break;
                case "-": res = this.first_num - second; break;
                case "*": res = this.first_num * second; break;
                case "/": res = this.first_num / second; break;
                case "^": res = (int)Math.Pow(this.first_num, second); break;
                case "grad(1)": res = Math.Atan(second / this.first_num) * (180 / Math.PI); break;
                case "grad(2)": res = Math.Atan(this.first_num / second) * (180 / Math.PI); break;
                case "lenght": res = Math.Sqrt(Math.Pow(this.first_num, 2) + Math.Pow(second, 2)); break;
            }
            this.okno.Text = res.ToString();
        }

        private void b_clear_Click(object sender, EventArgs e)
        {
            this.okno.Text = "0";
            this.first_num = 0;
            this.action = " ";
        }

        private void b_dot_Click(object sender, EventArgs e)
        {
            string text = this.okno.Text;

            if (!text.Contains(","))
                this.okno.Text = text + ",";
                        
        }
    }
}
