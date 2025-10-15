using FlaxEngine;
using FlaxEngine.GUI;
using System.Collections.Generic;

namespace Game;

public class GrzybobranieManagement : Question
{
    private UIControl Billy { get; set; }
    private List<UIControl> Piekielniki = new();
    private List<UIControl> MiesoKopacza = new();
    private UIControl TimeRemainingLabel { get; set; }
    private AudioSource Ostroznie { get; set; }
    private AudioSource Win { get; set; }

    public GrzybobranieManagement(Prefab prefab, QuestionData questionData) : base(prefab, questionData)
    {
        Billy = PrefabManage.FindActor<UIControl>("Billy");
        Billy.Get<Button>().ButtonClicked += PlayOstroznie;
        Ostroznie = PrefabManage.FindActor<AudioSource>("AudioSource");
        Win = PrefabManage.FindActor<AudioSource>("Win");
        TimeRemaining = TimeLimit;
        TimeRemainingLabel = PrefabManage.FindActor<UIControl>("TimeRemaining");
        TimeRemainingLabel.Get<Label>().Text = $"Pozostało: {Mathf.CeilToInt(TimeRemaining)}";
        int i;
        
        for (i = 1; i <= 10; i++)
        {
            Piekielniki.Add(PrefabManage.FindActor<UIControl>($"Piekielnik{i}"));
            Piekielniki[i - 1].Get<Button>().ButtonClicked += PiekielnikClicked;
        }
        for (i = 1; i <= 5; i++)
        {
            MiesoKopacza.Add(PrefabManage.FindActor<UIControl>($"MiesoKopacza{i}"));
            MiesoKopacza[i - 1].Get<Button>().ButtonClicked += MiesoKopaczaClicked;
        }

        StartTimer();
    }

    private float TimeLimit = 20f;
    private float TimeRemaining;
    private bool IsRunning = false;
    private bool WasPlayingWin = false;

    public override void OnUpdate()
    {
        CheckPiekielniki();

        if (IsRunning)
        {
            CountTime();
        }

        WinDelay();
    }

    private void PiekielnikClicked(Button button)
    {
        button.Visible = false;
        button.ButtonClicked -= PiekielnikClicked;
    }

    private void MiesoKopaczaClicked(Button button)
    {
        FinishQuestion();
    }

    private void PlayOstroznie(Button button)
    {
        Ostroznie.Play();
    }

    private void StartTimer()
    {
        TimeRemaining = TimeLimit;
        IsRunning = true;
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

    private void CheckPiekielniki()
    {
        foreach (var piekielnik in Piekielniki)
        {
            if (piekielnik.Get<Button>().Visible == false)
            {
                Piekielniki.Remove(piekielnik);
                Destroy(piekielnik);
            }
        }

        if (Piekielniki.Count == 0)
        {
            Win.Play();
            StopTimer();
            CorrectAnswer();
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
