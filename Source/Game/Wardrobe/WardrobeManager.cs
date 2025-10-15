using FlaxEngine;
using FlaxEngine.GUI;
using System.Collections.Generic;

namespace Game;

public class WardrobeManager : Question
{
    public WardrobeManager(Prefab prefab, QuestionData questionData) : base(prefab, questionData)
    {
        this.Shrek = this.PrefabManage.FindActor<UIControl>("Shrek");
        this.Shrek.Get<Button>().ButtonClicked += CorrectOutfit;
        this.TheRest.Add(this.PrefabManage.FindActor<UIControl>("Balenciaga"));
        this.TheRest.Add(this.PrefabManage.FindActor<UIControl>("ChuopPrzebranyZaBabe"));
        this.TheRest.Add(this.PrefabManage.FindActor<UIControl>("Garniak"));

        foreach (UIControl control in this.TheRest)
        {
            control.Get<Button>().ButtonClicked += InCorrectOutfit;
        }
    }

    private UIControl Shrek { get; set; }
    private List<UIControl> TheRest = new();

    private void CorrectOutfit(Button button)
    {
        this.IsAnswerCorrect = true;
        FinishQuestion();
    }

    private void InCorrectOutfit(Button button)
    {
        FinishQuestion();
    }
}
