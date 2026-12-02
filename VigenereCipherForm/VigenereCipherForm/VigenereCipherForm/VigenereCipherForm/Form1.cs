using System.Drawing.Printing;

namespace VigenereCipherForm
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            VigenereCipher();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFile = new OpenFileDialog())
            {
                openFile.Title = "Оберіть текстовий файл";
                openFile.Filter = "Текстові файли (*.txt)|*.txt";

                if (openFile.ShowDialog() == DialogResult.OK)
                {
                    textBox1.Text = openFile.FileName;
                }
            }
        }

        void VigenereCipher()
        {
            string alphabet = "АБВГҐДЕЄЖЗИІЇЙКЛМНОПРСТУФХЦЧШЩЬЮЯ";
            string path = textBox1.Text;
            string key = textBox2.Text.ToUpper();
            string result = "";

            int keyIndex = 0;

            CheckBox? encrypt = FindCheckBox(this, "Шифрування");
            CheckBox? decrypt = FindCheckBox(this, "Дешифрування");

            if (encrypt == null || decrypt == null)
            {
                MessageBox.Show("Не знайдено елементи вибору режиму!");
                return;
            }

            if (File.Exists(path) == false)
            {
                MessageBox.Show("Файл не знайдено!");
                return;
            }

            if (Path.GetExtension(path).ToLower() != ".txt")
            {
                MessageBox.Show("Оберіть файл формату TXT!");
                return;
            }

            if (key.Length == 0)
            {
                MessageBox.Show("Введіть ключове слово!");
                return;
            }

            for (int i = 0; i < key.Length; i++)
            {
                if (alphabet.IndexOf(key[i]) == -1)
                {
                    MessageBox.Show("Некоректне ключове слово!");
                    return;
                }
            }

            try
            {
                string text = File.ReadAllText(path).ToUpper();

                if (text.Length == 0)
                {
                    MessageBox.Show("Файл порожній!");
                    return;
                }

                if (encrypt.Checked == true &&
                    decrypt.Checked == true)
                {
                    MessageBox.Show("Виберіть лише один режим: шифрування або дешифрування.");
                    return;
                }

                else if (encrypt.Checked == true)
                {
                    for (int i = 0; i < text.Length; i++)
                    {
                        int index = alphabet.IndexOf(text[i]);

                        if (index != -1)
                        {
                            int shift = alphabet.IndexOf(
                                key[keyIndex % key.Length]);

                            int newIndex = (index + shift)
                                           % alphabet.Length;

                            result += alphabet[newIndex];

                            keyIndex++;
                        }
                        else
                        {
                            result += text[i];
                        }
                    }
                }

                else if (decrypt.Checked == true)
                {
                    for (int i = 0; i < text.Length; i++)
                    {
                        int index = alphabet.IndexOf(text[i]);

                        if (index != -1)
                        {
                            int shift = alphabet.IndexOf(
                                key[keyIndex % key.Length]);

                            int newIndex = (index - shift + alphabet.Length)
                                           % alphabet.Length;

                            result += alphabet[newIndex];

                            keyIndex++;
                        }
                        else
                        {
                            result += text[i];
                        }
                    }
                }

                else
                {
                    MessageBox.Show("Виберіть режим: шифрування або дешифрування.");
                    return;
                }

                using (SaveFileDialog saveFile = new SaveFileDialog())
                {
                    saveFile.Title = "Зберегти результат";

                    saveFile.Filter = "PDF-файли (*.pdf)|*.pdf|" +
                                      "Текстові файли (*.txt)|*.txt";

                    saveFile.AddExtension = true;

                    if (encrypt.Checked == true)
                    {
                        saveFile.FileName = "EncryptedText";
                    }
                    else
                    {
                        saveFile.FileName = "DecryptedText";
                    }

                    if (saveFile.ShowDialog() == DialogResult.OK)
                    {
                        if (Path.GetExtension(saveFile.FileName)
                                .ToLower() == ".txt")
                        {
                            File.WriteAllText(saveFile.FileName, result);
                        }

                        else if (Path.GetExtension(saveFile.FileName)
                                     .ToLower() == ".pdf")
                        {
                            CreatePDF(result, saveFile.FileName);
                        }

                        else
                        {
                            MessageBox.Show("Некоректний формат файлу!");
                            return;
                        }

                        label3.Text = "Файл успішно створено!";
                    }
                    else
                    {
                        label3.Text = "Збереження скасовано.";
                    }
                }
            }

            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        CheckBox? FindCheckBox(Control parent, string name)
        {
            for (int i = 0; i < parent.Controls.Count; i++)
            {
                Control control = parent.Controls[i];

                if (control is CheckBox checkBox &&
                    checkBox.Text.Trim() == name)
                {
                    return checkBox;
                }

                CheckBox? found = FindCheckBox(control, name);

                if (found != null)
                {
                    return found;
                }
            }

            return null;
        }

        void CreatePDF(string text, string path)
        {
            using (PrintDocument document = new PrintDocument())
            using (Font font = new Font("Arial", 12))
            using (StringFormat format = new StringFormat())
            {
                document.PrinterSettings.PrinterName =
                    "Microsoft Print to PDF";

                if (document.PrinterSettings.IsValid == false)
                {
                    throw new Exception(
                        "Microsoft Print to PDF недоступний!");
                }

                document.PrinterSettings.PrintToFile = true;
                document.PrinterSettings.PrintFileName = path;

                document.PrintController =
                    new StandardPrintController();

                document.DefaultPageSettings.Margins =
                    new Margins(50, 50, 50, 50);

                format.FormatFlags = StringFormatFlags.LineLimit;

                string remainingText = text;

                document.PrintPage += (sender, e) =>
                {
                    Graphics graphics = e.Graphics ??
                        throw new Exception("Помилка друку!");

                    int charactersFitted;
                    int linesFilled;

                    graphics.MeasureString(
                        remainingText,
                        font,
                        e.MarginBounds.Size,
                        format,
                        out charactersFitted,
                        out linesFilled);

                    if (charactersFitted == 0)
                    {
                        throw new Exception(
                            "Не вдалося розмістити текст!");
                    }

                    graphics.DrawString(
                        remainingText.Substring(0, charactersFitted),
                        font,
                        Brushes.Black,
                        e.MarginBounds,
                        format);

                    remainingText =
                        remainingText.Substring(charactersFitted);

                    e.HasMorePages = remainingText.Length > 0;
                };

                document.Print();
            }
        }
    }
}
