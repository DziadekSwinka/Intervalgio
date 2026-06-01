namespace Intervalingo;

public partial class ListenPage : ContentPage
{
    SimpleSoundPlayer soundPlayer = new SimpleSoundPlayer();
    List<IntervalAnswer> intervals = IntervalAnswer.GetAllIntervals();

    double baseNote = 261.63; // C4

    public ListenPage()
    {
        InitializeComponent();
        MakeButtons();
    }

    void MakeButtons()
    {
        for (int i = 0; i < intervals.Count; i++)
        {
            Button button = new Button();
            button.Text = intervals[i].Name + " (" + intervals[i].Semitones + " półtonów)";
            button.BindingContext = intervals[i];
            button.BackgroundColor = Colors.White;
            button.TextColor = Color.FromArgb("#18202A");
            button.BorderColor = Color.FromArgb("#DED6CA");
            button.BorderWidth = 1;
            button.CornerRadius = 8;
            button.HeightRequest = 36;
            button.FontSize = 13;
            button.Padding = new Thickness(8, 0);
            button.Clicked += IntervalClicked;

            IntervalButtons.Children.Add(button);
        }
    }

    async void IntervalClicked(object? sender, EventArgs e)
    {
        Button button = (Button)sender!;
        IntervalAnswer interval = (IntervalAnswer)button.BindingContext;

        InfoLabel.Text = "Gram: " + interval.Name;

        double secondNote = baseNote * Math.Pow(2, interval.Semitones / 12.0);
        await soundPlayer.PlayTwoNotes(baseNote, secondNote);

        InfoLabel.Text = "Dźwięk bazowy: C4";
    }
}
