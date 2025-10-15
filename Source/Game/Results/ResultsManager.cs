using FlaxEngine;
using FlaxEngine.GUI;

namespace Game;

public class ResultsManager : Script
{
    private Prefab ResultsPrefab { get; set; }
    private Actor PrefabManage { get; set; }
    private ProgressBar MenskiProgressBar { get; set; }
    private Label ScoreLabel { get; set; }
    private UIControl EndingButton { get; set; }
    private AudioSource SmallPP { get; set; }
    private AudioSource AveragePP { get; set; }
    private AudioSource BigPP { get; set; }
    private AudioSource EnormousPP { get; set; }
    private AudioSource BECAREFULWITHTHAT { get; set; }
    private AudioSource BackgroundMusic { get; set; }

    private int CurrentScore = 0;
    public float CurrentScoreFloat = 0;
    private int PlayersScore { get; set; }
    private int MaxScore { get; set; }
    public bool ShowFinal {  get; set; }

    public ResultsManager(Prefab _prefab, int _playersScore, int _maxScore)
    {
        this.ResultsPrefab = _prefab;
        this.PlayersScore = _playersScore;
        this.MaxScore = _maxScore;

        // Load Prefab
        this.PrefabManage = PrefabManager.SpawnPrefab(ResultsPrefab);
        this.MenskiProgressBar = this.PrefabManage.FindActor<UIControl>("Menski_Meter").Get<ProgressBar>();
        this.ScoreLabel = this.PrefabManage.FindActor<UIControl>("Score").Get<Label>();
        this.EndingButton = this.PrefabManage.FindActor<UIControl>("Ending");
        this.EndingButton.Get<Button>().ButtonClicked += SetFinal;
        this.EndingButton.IsActive = false;
        this.SmallPP = this.PrefabManage.FindActor<AudioSource>("5cm");
        this.AveragePP = this.PrefabManage.FindActor<AudioSource>("8cm");
        this.BigPP = this.PrefabManage.FindActor<AudioSource>("69cm");
        this.EnormousPP = this.PrefabManage.FindActor<AudioSource>("3m");
        this.BECAREFULWITHTHAT = this.PrefabManage.FindActor<AudioSource>("Ostroznie");
        this.BackgroundMusic = this.PrefabManage.FindActor<AudioSource>("ResultsBackgroundMusic");
        this.BackgroundMusic.Play();
        this.MenskiProgressBar.Minimum = 0;
        this.MenskiProgressBar.Value = 0;
        SetScoreLabel();
    }

    public override void OnUpdate()
    {
        if (this.CurrentScore < this.PlayersScore)
        {
            this.CurrentScoreFloat += 5f * Time.DeltaTime;
            this.CurrentScore = Mathf.FloorToInt(this.CurrentScoreFloat);
            this.MenskiProgressBar.Value = this.CurrentScore;
            SetScoreLabel();
        }
        else if (this.CurrentScore > this.PlayersScore)
        {
            this.CurrentScore = this.PlayersScore;
            this.MenskiProgressBar.Value = this.CurrentScore;
            SetScoreLabel();
        }

        if (this.CurrentScore == this.PlayersScore)
        {
            this.EndingButton.IsActive = true;
        }
    }

    private void SetScoreLabel()
    {
        ScoreLabel.Text = $"{CurrentScore.ToString()}/{MaxScore.ToString()}";
        CheckProgressState();
    }

    private void CheckProgressState()
    {
        switch (this.CurrentScore)
        {
            case 10:
                this.SmallPP.Play();
                break;
            case 20:
                this.AveragePP.Play();
                break;
            case 30:
                this.BigPP.Play();
                break;
            case 40:
                this.EnormousPP.Play();
                break;
            case 50:
                this.BECAREFULWITHTHAT.Play();
                break;
        }
    }

    private void SetFinal(Button button)
    {
        this.ShowFinal = true;
        Destroy(this.PrefabManage);
    }
}
