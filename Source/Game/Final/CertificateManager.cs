using FlaxEngine;
using FlaxEngine.GUI;

namespace Game;

public class CertificateManager : Script
{
    public bool GotCertificate = false;
    private Prefab CertPrefab { get; set; }
    private Actor PrefabManage { get; set; }
    private Button GetCert { get; set; }

    public CertificateManager(Prefab _prefab)
    {
        CertPrefab = _prefab;
        PrefabManage = PrefabManager.SpawnPrefab(_prefab);
        GetCert = PrefabManage.FindActor<UIControl>("ReceiveCert").Get<Button>();
        GetCert.ButtonClicked += GotCert;
    }

    private void GotCert(Button button)
    {
        GotCertificate = true;
        Destroy(PrefabManage);
    }
}
