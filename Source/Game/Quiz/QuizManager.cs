using FlaxEngine;
using System.Collections.Generic;
using System.Linq;

namespace Game;

public class QuizManager : Script
{
    public SceneReference MainMenuScene { get; set; }
    public Texture[] Textures { get; set; }
    public List<JsonAsset> QuestionData { get; set; }
    public UICanvas VideoBackground {  get; set; }
    public VideoPlayer VideoPlayer { get; set; }
    public AudioSource AudioSource { get; set; }
    public Prefab NormalQuestionPrefab { get; set; }
    public Prefab NormalMultiSelectQuestionPrefab { get; set; }
    public Prefab BoyPrefab { get; set; }
    public Prefab AssClickerPrefab { get; set; }
    public Prefab WardrobePrefab { get; set; }
    public Prefab PatriotPrefab { get; set; }
    public Prefab GrzybobraniePrefab { get; set; }
    public Prefab MenskoscPlusPrefab { get; set; }
    public Prefab MenskoscMinusPrefab { get; set; }
    public Prefab ResultsPrefab { get; set; }
    public Prefab CertificatePrefab { get; set; }
    public Prefab FinalPrefab { get; set; }
    private Question CurrentQuestion { get; set; }
    private MenskoscPlus MenskoscPlus { get; set; }
    private ResultsManager ResultsManager { get; set; }
    private FinalManager FinalManager { get; set; }
    private CertificateManager CertificateManager { get; set; }

    public int Score;
    private int MaxScore;
    private int CurrentQuestionId = 0;
    private QuestionData CurrentQuestionData;

    public override void OnStart()
    {
        foreach (var texture in Textures)
        {
            if (!texture.IsLoaded)
            {
                texture.WaitForLoaded();
            }
        }

        Score = 0;
        MaxScore = QuestionData.Count;
        CurrentQuestionData = QuestionData.First().Instance as QuestionData;
        CurrentQuestionData.Id = CurrentQuestionId + 1;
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
            if (ResultsManager.ShowFinal)
            {
                ShowFinal();
            }
        }

        if (CertificateManager != null)
        {
            if (CertificateManager.GotCertificate)
            {
                CertificateManager = null;
                FinalManager = new(FinalPrefab, Score);
            }
        }

        if (FinalManager != null)
        {
            FinalManager.OnUpdate();
            if (FinalManager.TestIsDone)
            {
                EndTest();
            }
        }

        if (Input.GetKeyUp(KeyboardKeys.Escape))
        {
            EndTest();
        }
            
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
                break;
            case QuestionType.Clicker:
                CurrentQuestion = new AssClicker(AssClickerPrefab, CurrentQuestionData);
                break;
            case QuestionType.Wardrobe:
                CurrentQuestion = new WardrobeManager(WardrobePrefab, CurrentQuestionData);
                break;
            case QuestionType.Patriot:
                CurrentQuestion = new PatriotManager(PatriotPrefab, CurrentQuestionData);
                break;
            case QuestionType.FindMushrooms:
                CurrentQuestion = new GrzybobranieManagement(GrzybobraniePrefab, CurrentQuestionData);
                break;
            default:
                Debug.Log($"Pytanie nr. {CurrentQuestionData.Id} nie zostało załadowane.");
                break;
        }
    }

    private void CheckQuestionState()
    {
        if (CurrentQuestion.IsFinished)
        {
            if (CurrentQuestion.IsAnswerCorrect)
            {
                AddScore();
                ShowManlyness();
            }
            else
            {
                ShowNoManlyness();
            }

            CurrentQuestion = null;
            LoadNextQuestion();
        }
    }

    private void LoadNextQuestion()
    {
        if (CurrentQuestionId + 1 != QuestionData.Count)
        {
            CurrentQuestionId++;
            CurrentQuestionData = QuestionData[CurrentQuestionId].Instance as QuestionData;
            CurrentQuestionData.Id = CurrentQuestionId + 1;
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
        AudioSource.Stop();
        if (ResultsManager == null)
        {
            ResultsManager = new(ResultsPrefab, Score, MaxScore);
        }
    }

    private void ShowFinal()
    {
        Destroy(VideoBackground);
        Destroy(AudioSource);
        ResultsManager = null;
        if (Score == 50)
        {
            CertificateManager = new(CertificatePrefab);
        }
        else
        {
            FinalManager = new(FinalPrefab, Score);
        }
    }

    private void EndTest()
    {
        Level.ChangeSceneAsync(MainMenuScene);
    }
}
