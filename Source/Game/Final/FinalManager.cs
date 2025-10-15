using FlaxEngine;
using FlaxEngine.GUI;

namespace Game;

public class FinalManager : Script
{
    public bool TestIsDone = false;
    private Prefab FinalPrefab { get; set; }
    private Actor PrefabManage { get; set; }
    private Label Judgement1 { get; set; }
    private Label Judgement2 { get; set; }
    private VideoPlayer VeryLowPlayer { get; set; }
    private UIControl VeryLowVideoControl { get; set; }
    private VideoPlayer LowPlayer { get; set; }
    private UIControl LowVideoControl { get; set; }
    private VideoPlayer AvgPlayer { get; set; }
    private UIControl AvgVideoControl { get; set; }
    private VideoPlayer BigPlayer { get; set; }
    private UIControl BigVideoControl { get; set; }
    private VideoPlayer AlmostPlayer { get; set; }
    private UIControl AlmostVideoControl { get; set; }
    private VideoPlayer CertifiedManPlayer { get; set; }
    private UIControl CertifiedManVideoControl { get; set; }
    private VideoPlayer CurrentVideo {  get; set; }

    private int PlayersScore { get; set; }
    private bool DataSet = false;
    private PlayState VideoPlayState;
    private float TotalTime = 1000f;
    private bool VideoIsPlaying = false;

    public FinalManager(Prefab _prefab, int _playersScore)
    {
        FinalPrefab = _prefab;
        PrefabManage = PrefabManager.SpawnPrefab(_prefab);
        PlayersScore = _playersScore;
        Judgement1 = PrefabManage.FindActor<UIControl>("Judgement").Get<Label>();
        Judgement2 = PrefabManage.FindActor<UIControl>("Judgement2").Get<Label>();
        VeryLowPlayer = PrefabManage.FindActor<VideoPlayer>("VeryLowPlayer");
        VeryLowVideoControl = PrefabManage.FindActor<UIControl>("VeryLowVideoControl");
        LowPlayer = PrefabManage.FindActor<VideoPlayer>("LowPlayer");
        LowVideoControl = PrefabManage.FindActor<UIControl>("LowVideoControl");
        AvgPlayer = PrefabManage.FindActor<VideoPlayer>("AvgPlayer");
        AvgVideoControl = PrefabManage.FindActor<UIControl>("AvgVideoControl");
        BigPlayer = PrefabManage.FindActor<VideoPlayer>("BigPlayer");
        BigVideoControl = PrefabManage.FindActor<UIControl>("BigVideoControl");
        AlmostPlayer = PrefabManage.FindActor<VideoPlayer>("AlmostPlayer");
        AlmostVideoControl = PrefabManage.FindActor<UIControl>("AlmostVideoControl");
        CertifiedManPlayer = PrefabManage.FindActor<VideoPlayer>("CertifiedManPlayer");
        CertifiedManVideoControl = PrefabManage.FindActor<UIControl>("CertifiedManVideoControl");
    }

    public override void OnUpdate()
    {
        if (!DataSet)
        {
            SetData();
            DataSet = true;
        }

        
        if (VideoIsPlaying)
        {
            VerifyVideoTime();
        }
        else
        {
            VerifyVideoPlayerState();
        }
    }

    private void SetData()
    {
        switch (PlayersScore)
        {
            case <= 9:
                Judgement1.Text = JudgementText.VeryLowJudgement1;
                Judgement2.Text = JudgementText.VeryLowJudgement2;
                VeryLowVideoControl.IsActive = true;
                CurrentVideo = VeryLowPlayer;
                VideoPlayState = PlayState.AfterText;
                break;
            case > 9 and <= 19:
                Judgement1.Text = JudgementText.LowJudgement1;
                Judgement2.Text = JudgementText.LowJudgement2;
                LowVideoControl.IsActive = true;
                CurrentVideo = LowPlayer;
                VideoPlayState = PlayState.AfterText;
                break;
            case > 19 and <= 29:
                Judgement1.Text = JudgementText.AvgJudgement1;
                Judgement2.Text = JudgementText.AvgJudgement2;
                AvgVideoControl.IsActive = true;
                CurrentVideo = AvgPlayer;
                VideoPlayState = PlayState.AfterText;
                break;
            case > 29 and <= 39:
                Judgement1.Text = JudgementText.BigJudgement1;
                Judgement2.Text = JudgementText.BigJudgement2;
                BigVideoControl.IsActive = true;
                CurrentVideo = BigPlayer;
                VideoPlayState = PlayState.AfterText;
                break;
            case > 39 and <= 49:
                Judgement1.Text = JudgementText.AlmostJudgement1;
                Judgement2.Text = JudgementText.AlmostJudgement2;
                AlmostVideoControl.IsActive = true;
                CurrentVideo = AlmostPlayer;
                VideoPlayState = PlayState.OnStart;
                break;
            case 50:
                Judgement1.Text = JudgementText.CertifiedManJudgement1;
                Judgement2.Text = JudgementText.CertifiedManJudgement2;
                CertifiedManVideoControl.IsActive = true;
                CurrentVideo = CertifiedManPlayer;
                VideoPlayState = PlayState.AfterText;
                break;
        }
    }

    private void VerifyVideoPlayerState()
    {
        if (VideoPlayState == PlayState.OnStart)
        {
            CurrentVideo.Play();
            VideoIsPlaying = true;
            TotalTime = CurrentVideo.Duration;
        }
        else
        {
            if (this.Judgement2.TextColor.A == 1)
            {
                CurrentVideo.Play();
                VideoIsPlaying = true;
                TotalTime = CurrentVideo.Duration;
            }
        }
    }

    private void VerifyVideoTime()
    {
        if (VideoIsPlaying)
        {
            if (CurrentVideo.Time >= TotalTime)
            {
                TestIsDone = true;
            }
        }
    }

    private enum PlayState
    {
        OnStart,
        AfterText
    }
}
