using System;
using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [SerializeField]
    private Button startServerButton;

    [SerializeField]
    private Button startHostButton;

    [SerializeField]
    private Button startClientButton;

    [SerializeField]
    private Button excecutePhysicsButton;

    [SerializeField]
    private TextMeshProUGUI playersInGameText;

    [SerializeField]
    private TextMeshProUGUI score;

    public NetworkVariable<int> score1 = new NetworkVariable<int>();

    public NetworkVariable<int> score2 = new NetworkVariable<int>();

    [SerializeField]
    private TMP_InputField joinCodeInput;

    bool hasServerStarted = false;

    private void Awake()
    {
        Cursor.visible = true;
    }

    private void Update()
    {
        playersInGameText.text = $"Players In Game: {PlayersManager.Instance.PlayersInGame}";
    }

    public void TrackScore()
    {
        score.text = score1.Value + "/" + score2.Value;
    }

    private void Start()
    {
        startHostButton.onClick.AddListener(async () =>
        {
            if (RelayManager.Instance.IsRelayEnabled)
                await RelayManager.Instance.SetupRelay();

            if (NetworkManager.Singleton.StartHost())
            {
                Logger.Instance.LogInfo("Host started...");
            }
            else
            {
                Logger.Instance.LogInfo("Host could not be started...");
            }
            TrackScore();
        });

        startServerButton.onClick.AddListener(async () =>
        {
            if (RelayManager.Instance.IsRelayEnabled)
                await RelayManager.Instance.SetupRelay();

            if (NetworkManager.Singleton.StartServer())
            {
                Logger.Instance.LogInfo("Server started...");
            }
            else
            {
                Logger.Instance.LogInfo("Server could not be started...");
            }
            TrackScore();
        });

        startClientButton.onClick.AddListener(async () =>
        {
            Logger.Instance.LogInfo("Check");
            if (!string.IsNullOrEmpty(joinCodeInput.text))
            {
                Logger.Instance.LogInfo("Attempting to join with code: " + joinCodeInput.text);
                Logger.Instance.LogInfo("Joining");
                await RelayManager.Instance.JoinRelay(joinCodeInput.text);
            }

            if (NetworkManager.Singleton.StartClient())
                Logger.Instance.LogInfo("Client started...");
            else
                Logger.Instance.LogInfo("Unable to start client...");
            TrackScore();
        });

        NetworkManager.Singleton.OnServerStarted += () =>
        {
            hasServerStarted = true;
        };

        excecutePhysicsButton.onClick.AddListener(() =>
        {
            if (!hasServerStarted) return;

            SpawnController.Instance.SpawnObject();
        });
    }
}
