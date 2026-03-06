using System;

namespace WinFormsCalc;

public class Clock
{
    private System.Windows.Forms.Timer _secondTimer { get; set; }
    public event EventHandler SecondTick;

    private System.Windows.Forms.Timer  _predictionTimer { get; set; }
    public event EventHandler PredictionTick;

    public Clock()
    {
        _secondTimer = new System.Windows.Forms.Timer();
        _secondTimer.Interval = 1000;
        _secondTimer.Tick += (s, e) =>
            SecondTick?.Invoke(this, EventArgs.Empty);


        _predictionTimer = new System.Windows.Forms.Timer();
        _predictionTimer.Interval = 10000;
        _predictionTimer.Tick += (s, e) =>
            PredictionTick?.Invoke(this, new Arguments());
    }

    public void Start()
    {
        _secondTimer.Start();
        _predictionTimer.Start();
    }
}

public class Arguments : EventArgs
{
    private List<string> Predictions { get; } = new List<string>
        {
            "Great news is coming.",
            "A pleasant surprise awaits you.",
            "Today is a good day to start something new.",
            "Success will follow your efforts.",
            "An old friend will bring good news.",
            "A small step today leads to big results tomorrow.",
            "Luck will find you soon.",
            "Trust your intuition today.",
            "Something wonderful is about to happen.",
            "A new opportunity will appear soon."
        };
    private static readonly Random _random = new();
    public string Prediction;
    public int Interval { get; set; }
    public Arguments()
    {
        Prediction = Predictions[_random.Next(Predictions.Count)];
    }
}
