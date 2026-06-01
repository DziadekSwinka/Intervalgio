namespace Intervalingo;

public partial class MainPage : ContentPage
{
    Random random = new Random();
    SimpleSoundPlayer soundPlayer = new SimpleSoundPlayer();

    List<IntervalAnswer> intervals = IntervalAnswer.GetAllIntervals();

    double[] notes =
    {
        261.63, // C4
        293.66, // D4
        329.63, // E4
        349.23, // F4
        392.00, // G4
        440.00  // A4
    };

    IntervalAnswer correctAnswer = new IntervalAnswer("", 0, 1);
    double firstNote = 0;
    int score = 0;
    int questionNumber = 1;
    int answeredQuestions = 0;
    int chances = 3;

    public MainPage()
    {
        InitializeComponent();
        MakeAnswerButtons();
        NewQuestion();
    }

    void MakeAnswerButtons()
    {
        for (int i = 0; i < intervals.Count; i++)
        {
            Button button = new Button();
            button.Text = intervals[i].Name;
            button.BindingContext = intervals[i];
            button.BackgroundColor = Colors.White;
            button.TextColor = Color.FromArgb("#18202A");
            button.BorderColor = Color.FromArgb("#DED6CA");
            button.BorderWidth = 1;
            button.CornerRadius = 8;
            button.HeightRequest = 46;
            button.Margin = new Thickness(0, 0, 8, 8);
            button.Clicked += AnswerClicked;

            AnswerOptions.Children.Add(button);
        }
    }

    void NewQuestion()
    {
        int level = GetLevel();
        List<IntervalAnswer> availableIntervals = new List<IntervalAnswer>();

        for (int i = 0; i < intervals.Count; i++)
        {
            if (intervals[i].Level <= level)
            {
                availableIntervals.Add(intervals[i]);
            }
        }

        firstNote = notes[random.Next(notes.Length)];
        correctAnswer = availableIntervals[random.Next(availableIntervals.Count)];

        RoundLabel.Text = "Pytanie " + questionNumber;
        ScoreLabel.Text = "Punkty: " + score;
        UpdateHearts();
        PromptLabel.Text = "Posluchaj dwoch dzwiekow.";
        FeedbackLabel.Text = "";

        UpdateLevelText();
        UpdateButtons();
    }

    async Task PlayQuestion()
    {
        PlayButton.IsEnabled = false;
        PromptLabel.Text = "Gram...";

        double secondNote = firstNote * Math.Pow(2, correctAnswer.Semitones / 12.0);
        await soundPlayer.PlayTwoNotes(firstNote, secondNote);

        PromptLabel.Text = "Jaki to interwal?";
        PlayButton.IsEnabled = true;
    }

    async void OnPlayClicked(object? sender, EventArgs e)
    {
        if (chances == 0)
        {
            return;
        }

        await PlayQuestion();
    }

    async void OnNextClicked(object? sender, EventArgs e)
    {
        if (chances == 0)
        {
            return;
        }

        questionNumber++;
        NewQuestion();
        await PlayQuestion();
    }

    async void AnswerClicked(object? sender, EventArgs e)
    {
        Button button = (Button)sender!;
        IntervalAnswer answer = (IntervalAnswer)button.BindingContext;

        answeredQuestions++;

        if (answer.Semitones == correctAnswer.Semitones)
        {
            score++;
            FeedbackLabel.Text = "Dobrze!";
            FeedbackLabel.TextColor = Color.FromArgb("#2F6F5E");
        }
        else
        {
            chances--;
            FeedbackLabel.Text = "Zla odpowiedz. To bylo: " + correctAnswer.Name;
            FeedbackLabel.TextColor = Color.FromArgb("#9D3F2F");
        }

        ScoreLabel.Text = "Punkty: " + score;
        UpdateHearts();

        if (chances == 0)
        {
            ShowGameOver();
            return;
        }

        await Task.Delay(1000);
        questionNumber++;
        NewQuestion();
        await PlayQuestion();
    }

    int GetLevel()
    {
        if (answeredQuestions < 5)
            return 1;

        if (answeredQuestions < 10)
            return 2;

        if (answeredQuestions < 15)
            return 3;

        if (answeredQuestions < 20)
            return 4;

        return 5;
    }

    void UpdateLevelText()
    {
        int level = GetLevel();
        int unlocked = 0;

        for (int i = 0; i < intervals.Count; i++)
        {
            if (intervals[i].Level <= level)
            {
                unlocked++;
            }
        }

        LevelLabel.Text = "Poziom " + level + " - odblokowane interwaly: " + unlocked + "/" + intervals.Count;

        if (level == 5)
        {
            UnlockLabel.Text = "Masz juz odblokowane wszystkie interwaly.";
            ProgressToNextLevel.Progress = 1;
        }
        else
        {
            int answersOnLevel = answeredQuestions % 5;
            int missing = 5 - answersOnLevel;

            UnlockLabel.Text = "Jeszcze " + missing + " odpowiedzi do kolejnego poziomu.";
            ProgressToNextLevel.Progress = answersOnLevel / 5.0;
        }
    }

    void UpdateButtons()
    {
        int level = GetLevel();

        for (int i = 0; i < AnswerOptions.Children.Count; i++)
        {
            Button button = (Button)AnswerOptions.Children[i];

            if (intervals[i].Level <= level)
            {
                button.Text = intervals[i].Name;
                button.IsEnabled = true;
                button.Opacity = 1;
            }
            else
            {
                button.Text = intervals[i].Name + " (poziom " + intervals[i].Level + ")";
                button.IsEnabled = false;
                button.Opacity = 0.45;
            }
        }
    }

    void ResetGame()
    {
        score = 0;
        questionNumber = 1;
        answeredQuestions = 0;
        chances = 3;

        GameView.IsVisible = true;
        GameOverView.IsVisible = false;
        NextButton.IsVisible = true;

        NewQuestion();
    }

    void UpdateHearts()
    {
        if (chances == 3)
        {
            ChancesLabel.Text = "♥ ♥ ♥";
        }
        else if (chances == 2)
        {
            ChancesLabel.Text = "♥ ♥ ♡";
        }
        else if (chances == 1)
        {
            ChancesLabel.Text = "♥ ♡ ♡";
        }
        else
        {
            ChancesLabel.Text = "♡ ♡ ♡";
        }
    }

    void ShowGameOver()
    {
        FinalScoreLabel.Text = "Wynik: " + score;
        GameView.IsVisible = false;
        GameOverView.IsVisible = true;
        NextButton.IsVisible = false;
    }

    void OnResetClicked(object? sender, EventArgs e)
    {
        ResetGame();
    }
}
