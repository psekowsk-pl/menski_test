using FlaxEngine;
using FlaxEngine.GUI;

namespace Game;

public class AssClicker : Question
{
    public AssClicker(Prefab prefab, QuestionData questionData) : base(prefab, questionData)
    {
        this.Prefab = prefab;
    }

    private UIControl Ass { get; set; }
    private UIControl AssClappedLabel { get; set; }
    private UIControl TimeRemainingLabel { get; set; }
    private AudioSource Spank1 { get; set; }
    private AudioSource Spank2 { get; set; }
    private AudioSource Ostroznie { get; set; }
    private AudioSource Win {  get; set; }

    private int Clicker = 0;
    private float TimeLimit = 10f;
    private float TimeRemaining;
    private bool IsRunning = false;

    public override void OnStart()
    {
        // Load Prefab
        this.Ass = this.PrefabManage.FindActor<UIControl>("Dupcia");
        this.Ass.Get<Button>().ButtonClicked += AssClicked;
        this.Ass.Get<Button>().ButtonClicked += StartTimer;
        this.AssClappedLabel = this.PrefabManage.FindActor<UIControl>("AssClapped");
        this.AssClappedLabel.Get<Label>().Text = $"Liczba klapsów: {this.Clicker}";
        this.TimeRemainingLabel = this.PrefabManage.FindActor<UIControl>("TimeRemaining");
        this.TimeRemainingLabel.Get<Label>().Text = $"Pozostało: {Mathf.CeilToInt(this.TimeRemaining)}";
        this.Spank1 = this.PrefabManage.FindActor<AudioSource>("Spank1");
        this.Spank2 = this.PrefabManage.FindActor<AudioSource>("Spank2");
        this.Ostroznie = this.PrefabManage.FindActor<AudioSource>("Ostroznie");
        this.Win = this.PrefabManage.FindActor<AudioSource>("Win");
    }

    public override void OnUpdate()
    {
        if (this.IsRunning)
        {
            CountTime();
        }
    }

    private void AssClicked(Button button)
    {
        this.Clicker++;
        this.Spank2.Play();
        this.AssClappedLabel.Get<Label>().Text = $"Liczba klapsów: {this.Clicker}";
        switch (this.Clicker)
        {
            case 25:
                this.Spank1.Play();
                break;
            case 45:
                this.Win.Play();
                break;
            case 58:
                this.Ostroznie.Play();
                break;
            case 69:
                IsAnswerCorrect = true;
                FinishQuestion();
                break;
        }
    }

    private void StartTimer(Button button)
    {
        this.TimeRemaining = this.TimeLimit;
        this.IsRunning = true;
        this.Ass.Get<Button>().ButtonClicked -= StartTimer;
    }

    private void CountTime()
    {
        if (!this.IsRunning)
            return;

        this.TimeRemaining -= Time.DeltaTime;
        this.TimeRemainingLabel.Get<Label>().Text = $"Pozostało: {Mathf.CeilToInt(this.TimeRemaining)}";

        if (this.TimeRemaining <= 0f)
        {
            this.IsRunning = false;
            OnTimerEnd();
        }
    }

    private void OnTimerEnd()
    {
        FinishQuestion();
        DestroyPrefab();
    }
}
