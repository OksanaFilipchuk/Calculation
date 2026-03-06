using System.Linq.Expressions;
using DTOs.DTO;

namespace WinFormsCalc
{
    public partial class Form1 : Form
    {
        CountService _service = new CountService();
        private Clock _clock;
        public Form1()
        {
            InitializeComponent();
            _clock = new Clock();
            _clock.SecondTick += Clock_SecondTick;
            _clock.PredictionTick += Clock_PredictionTick;
            _clock.Start();

        }

        private void Clock_SecondTick(object sender, EventArgs e)
        {
            label1.Text = DateTime.Now.ToString("HH:mm:ss");
        }

        private void Clock_PredictionTick(object sender, EventArgs e)
        {
            label2.Text = ((Arguments)e).Prediction;
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            resultLabel.Text = $"Result: counting...";
            button1.Enabled = false;
            try
            {
                var request = new NewCalculationDTO
                {
                    Expression = textBox1.Text,
                    SessionName = null,
                    SessionId = null
                };

                var result = await _service.CountAsync(request);
                resultLabel.Text = $"Result: {result.Value}";
                button1.Enabled = true;
            }
            catch (Exception ex)
            {
                resultLabel.Text = $"Something went wrong...";
            }
            finally
            {
                button1.Enabled = true;
            }

        }

        private void txtInput_TextChanged(object sender, EventArgs e)
        {
            button1.Enabled = !string.IsNullOrWhiteSpace(textBox1.Text);
        }

        // Add this method to your Form1 class to resolve CS0103
        private void Form1_Load(object sender, EventArgs e)
        {
            // You can leave this empty or add initialization code here if needed
        }


        private void button2_Click(object sender, EventArgs e)
        {
            resultLabel.Text = string.Empty;
            textBox1.Text = string.Empty;

        }
    }
}
