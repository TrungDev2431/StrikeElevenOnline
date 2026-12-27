using StrikeEleven.Core;
using StrikeEleven.UI;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEngine;

namespace StrikeEleven.Networking
{
    public class OnlineSessionController : MonoBehaviour
    {
        public const ushort DefaultPort = 7777;

        [SerializeField] private NetworkManager _networkManager;
        [SerializeField] private UnityTransport _transport;
        [SerializeField] private MatchManager _matchManager;
        [SerializeField] private MatchHUD _hud;

        public void Configure(NetworkManager networkManager, UnityTransport transport, MatchManager matchManager, MatchHUD hud)
        {
            _networkManager = networkManager;
            _transport = transport;
            _matchManager = matchManager;
            _hud = hud;
        }

        private void Awake()
        {
            if (_networkManager == null) _networkManager = FindFirstObjectByType<NetworkManager>();
            if (_transport == null && _networkManager != null) _transport = _networkManager.GetComponent<UnityTransport>();
            if (_matchManager == null) _matchManager = FindFirstObjectByType<MatchManager>();
            if (_hud == null) _hud = FindFirstObjectByType<MatchHUD>();
        }

        private void Start()
        {
            if (_hud != null)
            {
                if (_hud.HostButton != null)
                {
                    _hud.HostButton.onClick.RemoveListener(HandleHostClicked);
                    _hud.HostButton.onClick.AddListener(HandleHostClicked);
                }
                if (_hud.JoinButton != null)
                {
                    _hud.JoinButton.onClick.RemoveListener(HandleJoinClicked);
                    _hud.JoinButton.onClick.AddListener(HandleJoinClicked);
                }
            }

            if (_networkManager != null)
            {
                _networkManager.OnClientDisconnectCallback += HandleClientDisconnected;
            }
            if (_matchManager != null)
            {
                _matchManager.OnReturnedToMainMenu += ShutdownSessionIfRunning;
            }
        }

        private void OnDestroy()
        {
            if (_networkManager != null)
            {
                _networkManager.OnClientDisconnectCallback -= HandleClientDisconnected;
            }
            if (_matchManager != null)
            {
                _matchManager.OnReturnedToMainMenu -= ShutdownSessionIfRunning;
            }
        }

        private void HandleHostClicked()
        {
            StartHost(DefaultPort);
        }

        private void HandleJoinClicked()
        {
            string address = _hud != null && _hud.JoinAddressInput != null
                ? _hud.JoinAddressInput.text
                : "127.0.0.1";
            StartClient(address, DefaultPort);
        }

        public bool StartHost(ushort port = DefaultPort)
        {
            if (_networkManager == null || _transport == null)
            {
                _hud?.SetOnlineStatus(VietnameseStrings.OnlineMissingTransport);
                return false;
            }

            ShutdownSessionIfRunning();
            _transport.SetConnectionData("127.0.0.1", port, "0.0.0.0");
            bool started = _networkManager.StartHost();
            _hud?.SetOnlineStatus(started
                ? VietnameseStrings.FormatOnlineHosting(port)
                : VietnameseStrings.OnlineHostFailed);
            return started;
        }

        public bool StartClient(string address, ushort port = DefaultPort)
        {
            if (_networkManager == null || _transport == null)
            {
                _hud?.SetOnlineStatus(VietnameseStrings.OnlineMissingTransport);
                return false;
            }

            ShutdownSessionIfRunning();
            string cleanIp = string.IsNullOrWhiteSpace(address) ? "127.0.0.1" : address.Trim();
            _transport.SetConnectionData(cleanIp, port);
            bool started = _networkManager.StartClient();
            _hud?.SetOnlineStatus(started
                ? VietnameseStrings.FormatOnlineConnecting(cleanIp, port)
                : VietnameseStrings.FormatOnlineConnectFailed(cleanIp, port));
            return started;
        }

        public void ShutdownSessionIfRunning()
        {
            if (_networkManager != null && _networkManager.IsListening)
            {
                _networkManager.Shutdown();
            }
        }

        private void HandleClientDisconnected(ulong clientId)
        {
            if (_networkManager == null) return;
            if (_networkManager.IsServer) return;

            if (clientId == _networkManager.LocalClientId)
            {
                ShutdownSessionIfRunning();
                _matchManager?.OpenMainMenu();
                _hud?.ShowOnlinePanel();
                _hud?.SetOnlineStatus(VietnameseStrings.OnlineDisconnected);
            }
        }
    }
}
