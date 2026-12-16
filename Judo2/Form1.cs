using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Judo2
{
    public partial class Form1 : Form
    {
        private object lstSummary;

        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Retrieve input values
            string athleteName = textBox1.Text;
            string trainingPlan = cmb.SelectedItem as string ?? "";
            decimal weight = 0, competitionWeight = 0;
            int competitions = (int)numericUpDown2.Value;
            int coachingHours = (int)numericUpDown1.Value;
            decimal totalCost = 0;





            // Validate Inputs
            if (string.IsNullOrWhiteSpace(athleteName) || string.IsNullOrWhiteSpace(trainingPlan))
            {
                MessageBox.Show("Please enter all required fields.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(textBox3.Text, out weight) || !decimal.TryParse(textBox2.Text, out competitionWeight))
            {
                MessageBox.Show("Invalid weight values. Enter numbers only.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (coachingHours > 20)
            {
                MessageBox.Show("Maximum coaching hours per month is 20.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if ((trainingPlan == "Beginner" && competitions > 0))
            {
                MessageBox.Show("Beginner athletes cannot enter competitions.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal trainingCost = 0;

            switch (trainingPlan)
            {
                case "Beginner":
                    trainingCost = 50;
                    break;
                case "Intermediate":
                    trainingCost = 75;
                    break;
                case "Elite":
                    trainingCost = 100;
                    break;
                default:
                    trainingCost = 0;
                    break;
            }

            decimal competitionCost = competitions * 30;
            decimal coachingCost = coachingHours * 15;
            totalCost = (trainingCost * 4) + competitionCost + coachingCost;

            // Display Results
            ListBox lstSummary = new ListBox();
            lstSummary.Items.Clear();
            lstSummary.Items.Add("Athlete: {textbox1.Text}");
            lstSummary.Items.Add("Training Plan: {trainingPlan}");
            lstSummary.Items.Add("Training Cost: {trainingCost * 4:C}");
            lstSummary.Items.Add("Competitions Entered: {competitions} (Cost: {competitionCost:C})");
            lstSummary.Items.Add("Private Coaching: {coachingHours} hrs (Cost: {coachingCost:C})");
            lstSummary.Items.Add("Total Monthly Cost: {totalCost:C}");

            // Weight Comparison
            if (weight > competitionWeight)
            {
                lstSummary.Items.Add("Weight Check: {weight}kg (Above competition category)");
            }
            else if (weight < competitionWeight)
            {
                lstSummary.Items.Add("Weight Check: {weight}kg (Below competition category)");
            }
            else
            {
                lstSummary.Items.Add("Weight Check: {weight}kg (Perfect for category)");
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void lstSummary_SelectedIndexChanged(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection(@"Data Source=DESKTOP-2UQ48CR;Initial Catalog=KickBlastJudo; Integrated Security=true");
            SqlCommand cmd = new SqlCommand("SELECT * FROM Athletes2", conn);
            SqlDataAdapter d = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            d.Fill(dt);

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void cmb_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtWeight_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
        
    

