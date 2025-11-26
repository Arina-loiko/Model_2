using System.Runtime.ConstrainedExecution;

namespace _1234
{
    public partial class Form1 : Form
    {
        string text = "";
        string slowo = "";
        string slowo2 = "";
        public Form1()
        {
            
            InitializeComponent();
        }
        private void Words()
        {
            string[] words = text.Split(' ', '\n', '\r', '\t', ',', '.', '!', '?');
            int n = 0;
            foreach (string word in words)
            {
                if ( word ==  slowo )
                {
                    n++;
                }
            }
            label3.Text = $"?????????? ?????????? ????: {n}";
        }
        private void button1_Click(object sender, EventArgs e)
        {

            OpenFileDialog file = new OpenFileDialog();
            file.Filter = "????????? ????? (*.txt)|*.txt|??? ????? (*.*)|*.*";
            if (file.ShowDialog() == DialogResult.OK)
            {
                string put = file.FileName;
                text = File.ReadAllText(put);
                richTextBox1.Text = text;
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            saveFileDialog1.DefaultExt = ".txt";
            saveFileDialog1.Filter = "????????? ????? (*.txt)|*.txt|??? ????? (*.*)|*.*";
            DialogResult result = saveFileDialog1.ShowDialog();
            if (result == DialogResult.OK)
            {
                File.WriteAllText(saveFileDialog1.FileName , richTextBox1.Text);
            }


        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
           slowo = textBox1.Text;
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            slowo2 = textBox2.Text;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string textnew = richTextBox1.Text;
            Words();
            string up = textnew.Replace(slowo, slowo2);
            richTextBox1.Text = up;
            int index = 0;
            while ((index = richTextBox1.Text.IndexOf(slowo2 , index))!= -1)
            {
                richTextBox1.Select(index, slowo2.Length);
                richTextBox1.SelectionColor = Color.Red;
                index += slowo2.Length;
            }
           
        }
    }
}
