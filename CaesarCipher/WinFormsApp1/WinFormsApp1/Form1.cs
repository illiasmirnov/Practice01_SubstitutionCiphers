
using System.Threading.Tasks;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            CaesarCipher();
        }

        async void CaesarCipher()
        {
            string alphabet = "АБВГҐДЕЄЖЗИІЇЙКЛМНОПРСТУФХЦЧШЩЬЮЯ";
            string text = textBox1.Text.ToUpper();
            string result = "";

            int key = Convert.ToInt32(textBox2.Text);

            if (checkBox1.Checked == true && checkBox2.Checked == true)
            {
                MessageBox.Show("Виберіть лише один режим: шифрування або дешифрування.");
            }

            else if (checkBox1.Checked == true)
            {
                for (int i = 0; i < text.Length; i++)
                {
                    int index = alphabet.IndexOf(text[i]);

                    if (index != -1)
                    {
                        int newIndex = (index + key) % alphabet.Length;

                        result += alphabet[newIndex];
                    }
                    else
                    {
                        result += text[i];
                    }

                    label3.Text = result;

                    await Task.Delay(50);
                }
            }

            else if (checkBox2.Checked == true)
            {
                for (int i = 0; i < text.Length; i++)
                {
                    int index = alphabet.IndexOf(text[i]);

                    if (index != -1)
                    {
                        int newIndex = (index - key + alphabet.Length)
                                       % alphabet.Length;

                        result += alphabet[newIndex];
                    }
                    else
                    {
                        result += text[i];
                    }

                    label3.Text = result;

                    await Task.Delay(50);
                }
            }

            else
            {
                MessageBox.Show("Виберіть режим: шифрування або дешифрування.");
            }
        }
    }
}
