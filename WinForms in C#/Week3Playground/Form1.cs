namespace Week3Playground
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Address_Click(object sender, EventArgs e)
        {

        }

        private void listBoxChoices_SelectedIndexChanged(object sender, EventArgs e)
        {
            string program;

            program = listBoxChoices.GetItemText(listBoxChoices.SelectedItem);
            personCourse.Text = program.ToString();

        }
    }
}
