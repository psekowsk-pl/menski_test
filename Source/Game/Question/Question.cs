using FlaxEngine;
using FlaxEngine.GUI;

namespace Game;

public class Question : Script
{
    public bool IsFinished = false;
    public bool IsAnswerCorrect = false;
    public Prefab Prefab { get; set; }
    public Actor PrefabManage { get; set; }
    public UIControl QuestionLabel { get; set; }
    public UIControl QuestionId { get; set; }
    protected QuestionData QuestionData { get; set; }

    public Question(Prefab _prefab, QuestionData _questionData)
    {
        // Load Prefab
        this.Prefab = _prefab;
        this.PrefabManage = PrefabManager.SpawnPrefab(Prefab);
        this.QuestionData = _questionData;

        // Get Prefab UIControls data
        this.QuestionLabel = PrefabManage.FindActor<UIControl>("Question_Name");
        this.QuestionId = PrefabManage.FindActor<UIControl>("Question_Id_Text");
        this.QuestionLabel.Get<Label>().Text = this.QuestionData.Question;
        this.QuestionId.Get<Label>().Text = this.QuestionData.Id.ToString();
    }

    protected void DestroyPrefab(Button button = null)
    {
        Destroy(this.PrefabManage);
    }

    protected void CorrectAnswer(Button button = null)
    {
        this.IsAnswerCorrect = true;
    }

    protected void FinishQuestion(Button button = null)
    {
        this.IsFinished = true;
        DestroyPrefab();
    }
}
