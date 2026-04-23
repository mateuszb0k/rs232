namespace rs232

{
    using System.IO;
    public partial class Form1 : Form
    {
        private List<string> profanities = new List<string>();
        private string buffer = "";
        public Form1()
        {
            
            String line;
            StreamReader sr = new StreamReader("profanities.txt");
            line = sr.ReadLine();
            while (line != null)
            {
                profanities.Add(line);
                line = sr.ReadLine();
            }
            
            InitializeComponent();
            
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            int PreviousSelection = txt_msg.SelectionStart;
            for (int i = 0; i < profanities.Count; i++)
            {
                if (txt_msg.Text.Contains(profanities[i]))
                {
                    String censored = new String('*', profanities[i].Length);
                    txt_msg.Text = txt_msg.Text.Replace(profanities[i], censored);
                    txt_msg.SelectionStart = PreviousSelection;
                }
            }
            this.textBox1.Text = encode(txt_msg.Text);
        }

        private void button1_Click(object sender, EventArgs e)
        {


        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
        private string encode(string msg)
        {
            string encoded = "";
            for (int i = 0; i < msg.Length; i++)
            {
                int code = (int)msg[i];
                encoded += '0';
                for (int j = 0; j < 8; j++)
                {
                    int res = code & 1 << j;
                    if(res>0)
                    {
                        encoded += '1';
                    }
                    else
                    {
                        encoded += '0';
                    }

                }
                encoded += "11";
            }
            return encoded;
        }
    }
}
