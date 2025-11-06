using FlaxEngine;
using FlaxEngine.GUI;
using System.Collections.Generic;

namespace Game;

public class PatriotManager : Question
{
    public PatriotManager(Prefab prefab, QuestionData questionData) : base(prefab, questionData)
    {
        this.Patriot = this.PrefabManage.FindActor<UIControl>("Patriota");
        this.Patriot.Get<Button>().ButtonClicked += CorrectImage;
        this.PatriotToo.Add(this.PrefabManage.FindActor<UIControl>("TezPatriota1"));
        this.PatriotToo.Add(this.PrefabManage.FindActor<UIControl>("TezPatriota2"));
        this.PatriotToo.Add(this.PrefabManage.FindActor<UIControl>("TezPatriota3"));

        foreach (UIControl control in this.PatriotToo)
        {
            control.Get<Button>().ButtonClicked += InCorrectImage;
        }
    }

    private UIControl Patriot { get; set; }
    private List<UIControl> PatriotToo = new();

    private void CorrectImage(Button button)
    {
        this.IsAnswerCorrect = true;
        FinishQuestion();
    }

    private void InCorrectImage(Button button)
    {
        FinishQuestion();
    }
}
