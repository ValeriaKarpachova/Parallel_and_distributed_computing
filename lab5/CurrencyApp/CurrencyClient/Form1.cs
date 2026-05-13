using System;
using System.Windows.Forms;

namespace CurrencyClient
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            comboFrom.Items.AddRange(new string[] { "RUR", "UAH", "USD" });
            comboTo.Items.AddRange(new string[] { "RUR", "UAH", "USD" });

            comboFrom.SelectedIndex = 0; 
            comboTo.SelectedIndex = 2;   
        }

        private void buttonGetName_Click(object sender, EventArgs e)
        {
            string code = textBoxCode.Text.Trim();
            if (string.IsNullOrEmpty(code))
            {
                MessageBox.Show("Введіть код валюти!", "Увага",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var client = new CurrencyServiceRef.CurrencyServiceClient())
                {
                    string result = client.GetCurrencyFullName(code);
                    labelResult1.Text = "Результат: " + result;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка з'єднання:\n" + ex.Message,
                    "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonExpand_Click(object sender, EventArgs e)
        {
            string text = textBoxInput.Text;
            if (string.IsNullOrWhiteSpace(text))
            {
                MessageBox.Show("Введіть текст!", "Увага",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var client = new CurrencyServiceRef.CurrencyServiceClient())
                {
                    string result = client.ExpandCurrenciesInText(text);
                    textBoxOutput.Text = result;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка з'єднання:\n" + ex.Message,
                    "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonConvert_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(textBoxAmount.Text, out double amount))
            {
                MessageBox.Show("Введіть коректну суму!", "Увага",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string fromCurrency = comboFrom.SelectedItem?.ToString();
            string toCurrency = comboTo.SelectedItem?.ToString();

            if (fromCurrency == null || toCurrency == null)
            {
                MessageBox.Show("Оберіть валюти!", "Увага",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var client = new CurrencyServiceRef.CurrencyServiceClient())
                {
                    string result = client.ConvertCurrency(amount, fromCurrency, toCurrency);
                    labelConvertResult.Text = result;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка з'єднання:\n" + ex.Message,
                    "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonList_Click(object sender, EventArgs e)
        {
            try
            {
                using (var client = new CurrencyServiceRef.CurrencyServiceClient())
                {
                    string[] currencies = client.GetSupportedCurrencies();
                    listBoxCurrencies.Items.Clear();
                    foreach (string c in currencies)
                        listBoxCurrencies.Items.Add(c);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка з'єднання:\n" + ex.Message,
                    "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}