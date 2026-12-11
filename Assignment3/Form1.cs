using static System.Windows.Forms.LinkLabel;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Assignment3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {

            try
            {
                StreamWriter sw = new(AppDomain.CurrentDomain.BaseDirectory + "..\\..\\..\\PlayerNamed.txt");

                for (int i = 0; i < PlayerNames.Items.Count; i ++)
                {
                    sw.WriteLine(PlayerNames.Items[i]);
                }

                for (int i = 0; i < FirstTeamListBox.Items.Count; i++)
                {
                    sw.WriteLine(FirstTeamListBox.Items[i]);
                }

                for (int i = 0; i < SecondTeamListBox.Items.Count; i++)
                {
                    sw.WriteLine(SecondTeamListBox.Items[i]);
                }

                sw.Close();
            }
            catch
            {

            }
        }

        private void PopPlayerNames()
        {

            try
            {

                StreamReader sr = new(AppDomain.CurrentDomain.BaseDirectory + "..\\..\\..\\PlayerNamed.txt");

                String line = sr.ReadLine();

                while (line != null)
                {
                    PlayerNames.Items.Add(line);

                    line = sr.ReadLine();
                }

                sr.Close();

            }
            catch
            {
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

            PopPlayerNames();
        }

        private void PlayerNames_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void PlayerNames_KeyDown(object sender, KeyEventArgs e)
        {

            if (e.KeyCode == Keys.Enter)
            {

                e.SuppressKeyPress = true;

                if (PlayerNames.Text != "") { PlayerNames.Items.Add(PlayerNames.Text); }

                PlayerNames.Text = "";
            }
        }

        private void RestartButton_Click(object sender, EventArgs e)
        {
            FirstTeamListBox.Items.Clear();

            PlayerNames.Items.Clear();

            PopPlayerNames();
        }

        private void FirstTeamAddButton_Click(object sender, EventArgs e)
        {
            if (PlayerNames.Text == "") { return; }

            FirstTeamListBox.Items.Add(PlayerNames.Text);

            if (PlayerNames.Items.Contains(PlayerNames.Text)) { PlayerNames.Items.Remove(PlayerNames.Text); }

            PlayerNames.Text = "";
        }

        private void FirstTeamRemoveButton_Click(object sender, EventArgs e)
        {
            try
            {
                PlayerNames.Items.Add(FirstTeamListBox.Items[FirstTeamListBox.SelectedIndex]);

                FirstTeamListBox.Items.RemoveAt(FirstTeamListBox.SelectedIndex);
            }
            catch
            {
            }
        }

        private void SecondTeamAddButton_Click(object sender, EventArgs e)
        {
            if (PlayerNames.Text == "") { return; }

            SecondTeamListBox.Items.Add(PlayerNames.Text);

            if (PlayerNames.Items.Contains(PlayerNames.Text)) { PlayerNames.Items.Remove(PlayerNames.Text); }

            PlayerNames.Text = "";
        }

        private void SecondTeamRemoveButton_Click(object sender, EventArgs e)
        {
            try
            {
                PlayerNames.Items.Add(SecondTeamListBox.Items[SecondTeamListBox.SelectedIndex]);

                SecondTeamListBox.Items.RemoveAt(SecondTeamListBox.SelectedIndex);
            }
            catch
            {
            }
        }
    }
}
