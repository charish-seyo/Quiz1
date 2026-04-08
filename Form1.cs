namespace Quiz1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private double calculateGrade(double score)
        {
            return score / 100 * 85 + 15;
        }

        private double calculateGPA(double c1, double c2, double c3)
        {
            return (c1 + c2 + c3) / 3;
        }

        private double calculateAverage()
        {
            var student1GPA = Convert.ToDouble(txtStudent1GPA.Text);
            var student2GPA = Convert.ToDouble(txtStudent2GPA.Text);
            var student3GPA = Convert.ToDouble(txtStudent3GPA.Text);
            return (student1GPA + student2GPA + student3GPA) / 3;
        }

        private void btnStudent1_Click(object sender, EventArgs e)
        {
            txtStudent1CGC1.Text = calculateGrade(Convert.ToDouble(txtStudent1Score1.Text)).ToString("F2");
            txtStudent1CGC2.Text = calculateGrade(Convert.ToDouble(txtStudent1Score2.Text)).ToString("F2");
            txtStudent1CGC3.Text = calculateGrade(Convert.ToDouble(txtStudent1Score3.Text)).ToString("F2");
            txtStudent1GPA.Text = calculateGPA(Convert.ToDouble(txtStudent1CGC1.Text), 
                Convert.ToDouble(txtStudent1CGC2.Text), 
                Convert.ToDouble(txtStudent1CGC3.Text)).ToString("F2");
        }

        private void btnStudent2_Click(object sender, EventArgs e)
        {
            txtStudent2CGC1.Text = calculateGrade(Convert.ToDouble(txtStudent2Score1.Text)).ToString("F2");
            txtStudent2CGC2.Text = calculateGrade(Convert.ToDouble(txtStudent2Score2.Text)).ToString("F2");
            txtStudent2CGC3.Text = calculateGrade(Convert.ToDouble(txtStudent2Score3.Text)).ToString("F2");
            txtStudent2GPA.Text = calculateGPA(Convert.ToDouble(txtStudent2CGC1.Text),
                Convert.ToDouble(txtStudent2CGC2.Text),
                Convert.ToDouble(txtStudent2CGC3.Text)).ToString("F2");
        }

        private void btnStudent3_Click(object sender, EventArgs e)
        {
            txtStudent3CGC1.Text = calculateGrade(Convert.ToDouble(txtStudent3Score1.Text)).ToString("F2");
            txtStudent3CGC2.Text = calculateGrade(Convert.ToDouble(txtStudent3Score2.Text)).ToString("F2");
            txtStudent3CGC3.Text = calculateGrade(Convert.ToDouble(txtStudent3Score3.Text)).ToString("F2");
            txtStudent3GPA.Text = calculateGPA(Convert.ToDouble(txtStudent3CGC1.Text),
                Convert.ToDouble(txtStudent3CGC2.Text),
                Convert.ToDouble(txtStudent3CGC3.Text)).ToString("F2");
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            MessageBox.Show($"Student 1 Information\n\n" +
                $"Name: {txtStudent1Name.Text.Trim()}" +
                $"Program: {txtStudent1Program.Text.Trim()}" +
                $"Course 1: {txtStudent1C1.Text} - Score: {txtStudent1Score1.Text} (Grade: {txtStudent1CGC1.Text})" +
                $"Course 2: {txtStudent1C2.Text} - Score: {txtStudent1Score2.Text} (Grade: {txtStudent1CGC2.Text})" +
                $"Course 3: {txtStudent1C3.Text} - Score: {txtStudent1Score3.Text} (Grade: {txtStudent1CGC3.Text})" +
                $"GPA: {txtStudent1GPA.Text}" +
                $"Student 2 Information\n\n" +
                $"Name: {txtStudent2Name.Text.Trim()}" +
                $"Program: {txtStudent2Program.Text.Trim()}" +
                $"Course 1: {txtStudent2C1.Text} - Score: {txtStudent2Score1.Text} (Grade: {txtStudent2CGC1.Text})" +
                $"Course 2: {txtStudent2C2.Text} - Score: {txtStudent2Score2.Text} (Grade: {txtStudent2CGC2.Text})" +
                $"Course 3: {txtStudent2C3.Text} - Score: {txtStudent2Score3.Text} (Grade: {txtStudent2CGC3.Text})" +
                $"GPA: {txtStudent2GPA.Text}" +
                $"Student 3 Information\n\n" +
                $"Name: {txtStudent3Name.Text.Trim()}" +
                $"Program: {txtStudent3Program.Text.Trim()}" +
                $"Course 1: {txtStudent3C1.Text} - Score: {txtStudent3Score1.Text} (Grade: {txtStudent3CGC1.Text})" +
                $"Course 2: {txtStudent3C2.Text} - Score: {txtStudent3Score2.Text} (Grade: {txtStudent3CGC2.Text})" +
                $"Course 3: {txtStudent3C3.Text} - Score: {txtStudent3Score3.Text} (Grade: {txtStudent3CGC3.Text})" +
                $"GPA: {txtStudent3GPA.Text}"
                );
        }

        private void btnCompute_Click(object sender, EventArgs e)
        {
            lblAverage.Text = $"Average GPA: {calculateAverage():F2}";
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            foreach (Control control in this.Controls)
            {
                foreach (Control childControl in control.Controls)
                {
                    if (childControl is TextBox)
                    {
                        childControl.Text = string.Empty;
                    }
                }
            }
        }
    }
}
