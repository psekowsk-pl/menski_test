using FlaxEngine;
using FlaxEngine.GUI;
using System.Collections.Generic;

namespace Game;

public class NormalQuestionManager : Question
{
    public List<UIControl> AnswersButtons = new();
    public UIControl ConfirmButton { get; set; }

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
            i++;
        }
    }

    private void SetCorrectAnswer()
    {
        int i = 0;
        foreach (UIControl answerButton in AnswersButtons)
        {
            if (QuestionData.Answers[i].Id == QuestionData.CorrectAnswerId[0])
            {
                answerButton.Get<Button>().ButtonClicked += CorrectAnswer;
            }

            answerButton.Get<Button>().ButtonClicked += FinishQuestion;
            i++;
        }
    }
}
