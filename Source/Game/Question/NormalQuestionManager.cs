using FlaxEngine;
using FlaxEngine.GUI;
using System.Collections.Generic;
using System.Linq;

namespace Game;

public class NormalQuestionManager : Question
{
    public List<UIControl> AnswersButtons = new();
    public UIControl CorrectObject = new();
    public UIControl ConfirmButton { get; set; }
    private int SmallFont = 24;
    private int AvgFont = 36;
    private int BigFont = 48;

    public NormalQuestionManager(Prefab prefab, QuestionData questionData) : base(prefab, questionData) 
    {
        LoadAnswersText();
        SetCorrectAnswer();
    }

    private void LoadAnswersText()
    {
        int i;
        for (i = 1; i <= 4; i++)
        {
            AnswersButtons.Add(PrefabManage.FindActor<UIControl>($"Answer{i}"));
        }

        // Fill Prefab Answers
        i = 0;
        foreach (var answer in QuestionData.Answers)
        {
            AnswersButtons[i].Get<Button>().Text = answer.Answer;
            if (answer.Answer.Length <= 25)
            {
                AnswersButtons[i].Get<Button>().Font.Size = BigFont;
            }
            else if (answer.Answer.Length > 25 && answer.Answer.Length <= 50)
            {
                AnswersButtons[i].Get<Button>().Font.Size = AvgFont;
            }
            else
            {
                AnswersButtons[i].Get<Button>().Font.Size = SmallFont;
            }
            i++;
        }
    }

    private void SetCorrectAnswer()
    {
        int i = 0;
        foreach (UIControl answerButton in AnswersButtons)
        {

            if (QuestionData.CorrectAnswerId.Contains(QuestionData.Answers[i].Id))
            {
                answerButton.Get<Button>().ButtonClicked += CorrectAnswer;
            }

            answerButton.Get<Button>().ButtonClicked += FinishQuestion;
            i++;
        }

        if (QuestionData.CorrectObject)
        {
            CorrectObject = PrefabManage.FindActor<UIControl>($"CorrectObject");
            CorrectObject.Get<Button>().ButtonClicked += CorrectAnswer;
            CorrectObject.Get<Button>().ButtonClicked += FinishQuestion;
        }
    }
}
