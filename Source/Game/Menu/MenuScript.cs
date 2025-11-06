using FlaxEngine;
using FlaxEngine.GUI;

namespace Game;

public class MenuScript : Script
{
    public Texture[] Textures { get; set; }
    public UICanvas MainMenu {  get; set; }
    public UIControl LeaveButton { get; set; }
    public UIControl StartButton { get; set; }
    public SceneReference QuizScene { get; set; }

    public override void OnStart()
    {
        foreach (var texture in Textures)
        {
            if (!texture.IsLoaded)
            {
                texture.WaitForLoaded();
            }
        }
        
        MainMenu.IsActive = true;
        LeaveButton.Get<Button>().ButtonClicked += ExitGame;
        StartButton.Get<Button>().ButtonClicked += StartGame;
    }

    private void ExitGame(Button button)
    {
        Engine.RequestExit();
    }

    private void StartGame(Button button)
    {
        MainMenu.IsActive = false;
        Level.ChangeSceneAsync(QuizScene);
    }
}
