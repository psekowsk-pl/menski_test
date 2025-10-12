using FlaxEngine;

namespace Game;

public class MenskoscPlus : Script
{
    public bool IsActive { get; private set; }
    private Prefab Prefab { get; set; }
    private Actor PrefabManage { get; set; }
    private AudioSource AudioSource { get; set; }
    private bool WasPlaying = false;

    public MenskoscPlus(Prefab _prefab)
    {
        this.Prefab = _prefab;
    }
    
    public override void OnStart()
    {
        // Load Prefab
        this.PrefabManage = PrefabManager.SpawnPrefab(Prefab);
        this.AudioSource = this.PrefabManage.FindActor<AudioSource>("AudioSource");
        this.IsActive = true;
    }

    public override void OnUpdate()
    {
        if (!this.AudioSource.IsActuallyPlaying && WasPlaying)
        {
            DestroyPrefab();
        }

        WasPlaying = this.AudioSource.IsActuallyPlaying;
    }

    public void DestroyPrefab()
    {
        Destroy(this.PrefabManage);
        this.Prefab = null;
        this.PrefabManage = null;
        this.IsActive = false;
    }
}
