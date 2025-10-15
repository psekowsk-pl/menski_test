using FlaxEngine;
using FlaxEngine.GUI;

namespace Game;

public class AssClicker : Question
{
    private UIControl Ass { get; set; }
    private UIControl AssClappedLabel { get; set; }
    private UIControl TimeRemainingLabel { get; set; }
    private UIControl Pacifist { get; set; }
    private AudioSource Spank1 { get; set; }
    private AudioSource Ostroznie { get; set; }
    private AudioSource Win { get; set; }

    public AssClicker(Prefab prefab, QuestionData questionData) : base(prefab, questionData)
    {
        Ass = PrefabManage.FindActor<UIControl>("Dupcia");
        Ass.Get<Button>().ButtonClicked += AssClicked;
        Ass.Get<Button>().ButtonClicked += StartTimer;
        AssClappedLabel = PrefabManage.FindActor<UIControl>("AssClapped");
        AssClappedLabel.Get<Label>().Text = $"Liczba klapsów: {Clicker}";
        TimeRemaining = TimeLimit;
        TimeRemainingLabel = PrefabManage.FindActor<UIControl>("TimeRemaining");
        TimeRemainingLabel.Get<Label>().Text = $"Pozostało: {Mathf.CeilToInt(TimeRemaining)}";
        Spank1 = PrefabManage.FindActor<AudioSource>("Spank1");
        Ostroznie = PrefabManage.FindActor<AudioSource>("Ostroznie");
        Win = PrefabManage.FindActor<AudioSource>("Win");
        Pacifist = PrefabManage.FindActor<UIControl>("Pacifist");
        Pacifist.Get<Button>().ButtonClicked += FinishQuestion;
    }

    private int Clicker = 0;
    private float TimeLimit = 10f;
    private float TimeRemaining;
    private bool IsRunning = false;
    private bool WasPlayingWin = false;

    public override void OnUpdate()
    {
        if (IsRunning)
        {
            CountTime();
        }

        WinDelay();
    }

    private void AssClicked(Button button)
    {
        Clicker++;
        Spank1.Play();
        AssClappedLabel.Get<Label>().Text = $"Liczba klapsów: {Clicker}";
        switch (Clicker)
        {
            case 25:
                Ostroznie.Play();
                break;
            case 50:
                Ostroznie.Play();
                break;
            case 69:
                Spank1.Stop();
                StopTimer();
                Ass.Get<Button>().ButtonClicked -= AssClicked;
                Win.Play();
                CorrectAnswer();
                break;
        }
    }

    private void StartTimer(Button button)
    {
        TimeRemaining = TimeLimit;
        IsRunning = true;
        Ass.Get<Button>().ButtonClicked -= StartTimer;
        Pacifist.IsActive = false;
    }

    private void CountTime()
    {
        if (!IsRunning)
            return;

        TimeRemaining -= Time.DeltaTime;
        TimeRemainingLabel.Get<Label>().Text = $"Pozostało: {Mathf.CeilToInt(TimeRemaining)}";

        if (TimeRemaining <= 0f)
        {
            StopTimer();
            OnTimerEnd();
        }
    }

    private void WinDelay()
    {
        if (WasPlayingWin && !Win.IsActuallyPlaying)
        {
            OnTimerEnd();
        }

        WasPlayingWin = Win.IsActuallyPlaying;
    }

    private void StopTimer()
    {
        IsRunning = false;
    }

    private void OnTimerEnd()
    {
        FinishQuestion();
    }
}
