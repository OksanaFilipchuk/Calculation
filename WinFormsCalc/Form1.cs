using Calculator.Logic;
using DTOs.DTO;
using System.Text;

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

                ComputationDTO result = await _service.CountAsync(request);
                result = new ComputationDTO
                {
                    Id = result.Id,
                    SessionId = result.SessionId,
                    IsSuccess = result.IsSuccess,
                    Value = result.Value,
                    Expression = result.Expression,
                    Issues = result.Issues,
                    Position = result.Position
                };
                StringBuilder sb = new StringBuilder();
                foreach (var item in result)
                {

                    var propValue = (KeyValuePair<string, object?>)item;
                    string key = propValue.Key;
                    object? value = propValue.Value;

                    if (key == "Issues" && value is List<ValidationError> errors)
                    {
                        if (errors.Count < 1) continue;
                        sb.Append(result.IssuesString());
                        continue;
                    }

                    if (key == "Id" || key == "SessionId")
                    {
                        continue ;
                    }
                    sb.Append($"{key}: {value} ");
                }

                string resultText = sb.ToString();


                label3.Text = resultText;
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
