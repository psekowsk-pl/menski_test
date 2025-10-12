using FlaxEngine;
using FlaxEngine.GUI;
using System.Collections.Generic;
using System.Linq;

namespace Game;

public class NormalMultiSelectQuestionManager : Question
{
    public List<UIControl> AnswersButtons = new();
    public List<UIControl> AnswersButtonText = new();
    public UIControl ConfirmButton { get; set; }

    public NormalMultiSelectQuestionManager(Prefab prefab, QuestionData questionData) : base(prefab, questionData) 
    {
        // Get ConfirmButton
        this.ConfirmButton = PrefabManage.FindActor<UIControl>("Accept_Answers");
        this.ConfirmButton.Get<Button>().ButtonClicked += VerifyAnswers;
        this.ConfirmButton.Get<Button>().ButtonClicked += FinishQuestion;

        LoadAnswersText(this.QuestionData);
    }

    private void LoadAnswersText(QuestionData questionData)
    {
        int i;
        for (i = 1; i <= 4; i++)
        {
            AnswersButtons.Add(PrefabManage.FindActor<UIControl>($"Answer{i}"));
            AnswersButtonText.Add(PrefabManage.FindActor<UIControl>($"Answer{i}_Text"));
        }

        // Fill Prefab Answers
        i = 0;
        foreach (var answer in questionData.Answers)
        {
            AnswersButtonText[i].Get<Label>().Text = answer.Answer;
            i++;
        }
    }

    private void VerifyAnswers(Button button)
    {
        List<int> listOfAnswers = new();
        int index = 1;
        foreach (UIControl answerButton in this.AnswersButtons)
        {
            if (answerButton.Get<CheckBox>().Checked)
            {
                listOfAnswers.Add(index);
            }

            index++;
        }

        if (listOfAnswers.ToArray().SequenceEqual(this.QuestionData.CorrectAnswerId))
        {
            CorrectAnswer();
        }
    }
}
