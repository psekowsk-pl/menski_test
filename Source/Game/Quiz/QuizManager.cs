using FlaxEngine;
using System.Collections.Generic;
using System.Linq;

namespace Game;

public class QuizManager : Script
{
    public SceneReference MainMenuScene { get; set; }
    public List<JsonAsset> QuestionData { get; set; }
    public UICanvas VideoBackground {  get; set; }
    public VideoPlayer VideoPlayer { get; set; }
    public AudioSource AudioSource { get; set; }
    public Prefab NormalQuestionPrefab { get; set; }
    public Prefab NormalMultiSelectQuestionPrefab { get; set; }
    public Prefab BoyPrefab { get; set; }
    public Prefab AssClickerPrefab { get; set; }
    public Prefab MenskoscPlusPrefab { get; set; }
    public Prefab MenskoscMinusPrefab { get; set; }
    public Prefab ResultsPrefab { get; set; }
    private Question CurrentQuestion { get; set; }
    private MenskoscPlus MenskoscPlus { get; set; }
    private ResultsManager ResultsManager { get; set; }

    public int Score;
    private int MaxScore = 50;
    private int CurrentQuestionId = 0;
    private QuestionData CurrentQuestionData;

    public override void OnStart()
    {
        Score = 0;
        CurrentQuestionData = QuestionData.First().Instance as QuestionData;
        LoadQuestionObject();
    }

    public override void OnUpdate()
    {
        if (MenskoscPlus != null)
        {
            if (!MenskoscPlus.IsActive)
            {
                MenskoscPlus = null;
            }
            else
            {
                MenskoscPlus.OnUpdate();
            }
        }

        if (CurrentQuestion != null)
        {
            CurrentQuestion.OnUpdate();
            CheckQuestionState();
        }

        if (ResultsManager != null)
        {
            ResultsManager.OnUpdate();
        }

        if (Input.GetKeyUp(KeyboardKeys.Escape))
            Level.ChangeSceneAsync(MainMenuScene);
    }

    private void LoadQuestionObject()
    {
        if (!CurrentQuestionData.DisableVideo)
        {
            VideoPlayer.Play();
        }
        
        VideoBackground.IsActive = !CurrentQuestionData.DisableVideo;
        
        switch (CurrentQuestionData.QuestionType)
        {
            case QuestionType.Normal:
                CurrentQuestion = new NormalQuestionManager(NormalQuestionPrefab, CurrentQuestionData);
                break;
            case QuestionType.NormalMultiselect:
                CurrentQuestion = new NormalMultiSelectQuestionManager(NormalMultiSelectQuestionPrefab, CurrentQuestionData);
                break;
            case QuestionType.Boy:
                CurrentQuestion = new BoyMovement(BoyPrefab, CurrentQuestionData);
                CurrentQuestion.OnStart();
                break;
            case QuestionType.Clicker:
                CurrentQuestion = new AssClicker(AssClickerPrefab, CurrentQuestionData);
                CurrentQuestion.OnStart();
                break;
            default:
                Debug.Log($"Pytanie nr. {CurrentQuestionData.Id} nie zostało załadowane.");
                break;
        }
    }

    private void CheckQuestionState()
    {
        if (CurrentQuestion.IsFinished && CurrentQuestion.IsAnswerCorrect)
        {
            CurrentQuestion = null;
            AddScore();
            ShowManlyness();
            LoadNextQuestion();
        }
        else if (CurrentQuestion.IsFinished && !CurrentQuestion.IsAnswerCorrect)
        {
            CurrentQuestion = null;
            ShowNoManlyness();
            LoadNextQuestion();
        }
    }

    private void LoadNextQuestion()
    {
        if (CurrentQuestionId + 1 != QuestionData.Count)
        {
            CurrentQuestionId++;
            CurrentQuestionData = QuestionData[CurrentQuestionId].Instance as QuestionData;
            LoadQuestionObject();
        }
        else
        {
            ShowResults();
        }
    }

    private void ShowManlyness()
    {
        if (MenskoscPlus != null)
        {
            MenskoscPlus.DestroyPrefab();
            MenskoscPlus = null;
        }
        MenskoscPlus = new(MenskoscPlusPrefab);
        MenskoscPlus.OnStart();
    }

    private void ShowNoManlyness()
    {
        if (MenskoscPlus != null)
        {
            MenskoscPlus.DestroyPrefab();
            MenskoscPlus = null;
        }
        MenskoscPlus = new(MenskoscMinusPrefab);
        MenskoscPlus.OnStart();
    }


    private void AddScore()
    {
        Score++;
        if (Score >= MaxScore) Score = MaxScore;
    }

    private void ShowResults()
    {
        this.AudioSource.Stop();
        if (ResultsManager == null)
        {
            ResultsManager = new(ResultsPrefab, Score, MaxScore);
            ResultsManager.OnStart();
        }
    }
}
