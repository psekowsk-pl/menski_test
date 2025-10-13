using FlaxEngine;
using FlaxEngine.GUI;

namespace Game;

public class BoyMovement : Question
{
    public BoyMovement(Prefab prefab, QuestionData questionData) : base(prefab, questionData)
    {
        this.Prefab = prefab;
    }

    public float Speed = 300f;
    private UIControl Boy_Left { get; set; }
    private UIControl Boy_Right { get; set; }
    private UIControl MikuMiku { get; set; }
    private UIControl PienknyMenszczysna { get; set; }
    private AudioSource AudioSource { get; set; }

    public override void OnStart()
    {
        // Load Prefab
        this.Boy_Left = this.PrefabManage.FindActor<UIControl>("Boy_Left");
        this.Boy_Right = this.PrefabManage.FindActor<UIControl>("Boy_Right");
        this.AudioSource = this.PrefabManage.FindActor<AudioSource>("AudioSource");
        this.MikuMiku = this.PrefabManage.FindActor<UIControl>("MikuMiku");
        this.PienknyMenszczysna = this.PrefabManage.FindActor<UIControl>("PienknyMenszysna");
        this.PienknyMenszczysna.IsActive = false;
        this.Boy_Left.Get<Image>().Visible = true;
        this.Boy_Right.Get<Image>().Visible = false;
    }

    public override void OnUpdate()
    {
        ActivatePienknyMenszczysna();
        CheckPosition();
        BoyMove();
    }

    private void BoyMove()
    {
        float move = 0f;

        if (Input.GetMouseButton(MouseButton.Left))
        {
            if (this.Boy_Left.Position.X < this.PienknyMenszczysna.Position.X - 100f) return;
            this.Boy_Left.Get<Image>().Visible = true;
            this.Boy_Right.Get<Image>().Visible = false;
            move -= 1f;
        }

        if (Input.GetMouseButton(MouseButton.Right))
        {
            this.Boy_Left.Get<Image>().Visible = false;
            this.Boy_Right.Get<Image>().Visible = true;
            move += 1f;
        }

        Vector3 position = this.Boy_Left.Position;
        position.X += move * Speed * Time.DeltaTime;

        this.Boy_Left.Position = position;
        this.Boy_Right.Position = position;
    }

    private void ActivatePienknyMenszczysna()
    {
        if (this.Boy_Left.Position.X > this.MikuMiku.Position.X / 2 && !this.PienknyMenszczysna.IsActive)
        {
            this.PienknyMenszczysna.IsActive = true;
            this.AudioSource.Play();
        }
    }

    private void CheckPosition()
    {
        if (this.Boy_Left.Position.X <= this.PienknyMenszczysna.Position.X && this.PienknyMenszczysna.IsActive)
        {
            IsAnswerCorrect = true;
            FinishQuestion();
        }
        if (this.Boy_Left.Position.X >= this.MikuMiku.Position.X)
        {
            FinishQuestion();
        }
    }
}
