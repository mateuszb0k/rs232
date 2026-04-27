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
                String txt_msg_msg = txt_msg.Text.ToLower();

                if (txt_msg_msg.Contains(profanities[i]))
                {
                    String censored = new String('*', profanities[i].Length);
                    txt_msg.Text = txt_msg_msg.Replace(profanities[i], censored);
                    txt_msg.SelectionStart = PreviousSelection;
                }
            }
            this.textBox1.Text = encode(txt_msg.Text);
        }

        // send button
        private void button1_Click(object sender, EventArgs e)
        {
            decode(textBox1.Text);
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

        private void decode(string encoded_msg)
        {
            string decoded = "";
            
            for (int i = 0; i < encoded_msg.Length; i += 11)
            {
                // skipping damaged frames
                if (encoded_msg[i] != '0' || 
                    encoded_msg[i + 9] != '1' || 
                    encoded_msg[i + 10] != '1') continue;

                int letter_code = 0;

                for (int j = i + 8; j >= i + 1; --j)
                {
                    if (encoded_msg[j] == '1')
                    {
                        letter_code <<= 1;
                        letter_code |= 0x01;
                        
                    }
                    else
                    {
                        letter_code <<= 1;
                    }
                }
                decoded +=  ((char)letter_code).ToString() + "";
            }
            txt_decoded.Text = decoded;

        }
    }
}
