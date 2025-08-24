using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

namespace GameClient
{
    /// <summary>
    /// UI Controller for login screen
    /// </summary>
    public class LoginUI : MonoBehaviour
    {
        [Header("UI Elements")]
        public TMP_InputField usernameInput;
        public TMP_InputField passwordInput;
        public Button loginButton;
        public Button connectButton;
        public Button disconnectButton;
        public TMP_Text statusText;
        public TMP_Text connectionStatusText;
        public GameObject loginPanel;
        public GameObject characterSelectionPanel;
        
        [Header("Connection Settings")]
        public TMP_InputField serverIPInput;
        public TMP_InputField serverPortInput;
        
        [Header("Character Selection")]
        public Transform characterListParent;
        public GameObject characterButtonPrefab;
        
        private NetworkClient networkClient;
        private bool isLoggedIn = false;
        
        private void Start()
        {
            // Find NetworkClient in scene
            networkClient = FindObjectOfType<NetworkClient>();
            if (networkClient == null)
            {
                Debug.LogError("NetworkClient not found in scene!");
                return;
            }
            
            // Setup UI events
            SetupUIEvents();
            
            // Subscribe to network events
            SubscribeToNetworkEvents();
            
            // Initialize UI state
            InitializeUI();
        }
        
        private void SetupUIEvents()
        {
            loginButton.onClick.AddListener(OnLoginClicked);
            connectButton.onClick.AddListener(OnConnectClicked);
            disconnectButton.onClick.AddListener(OnDisconnectClicked);
            
            // Enable login button only when connected
            loginButton.interactable = false;
            
            // Set default values
            if (serverIPInput != null) serverIPInput.text = networkClient.serverIP;
            if (serverPortInput != null) serverPortInput.text = networkClient.serverPort.ToString();
        }
        
        private void SubscribeToNetworkEvents()
        {
            networkClient.OnConnected += OnConnected;
            networkClient.OnDisconnected += OnDisconnected;
            networkClient.OnConnectionError += OnConnectionError;
            networkClient.OnPacketReceived += OnPacketReceived;
        }
        
        private void OnDestroy()
        {
            if (networkClient != null)
            {
                networkClient.OnConnected -= OnConnected;
                networkClient.OnDisconnected -= OnDisconnected;
                networkClient.OnConnectionError -= OnConnectionError;
                networkClient.OnPacketReceived -= OnPacketReceived;
            }
        }
        
        private void InitializeUI()
        {
            ShowLoginPanel();
            UpdateConnectionStatus("Disconnected");
            UpdateStatus("Enter credentials and connect to server");
        }
        
        private void OnConnectClicked()
        {
            // Update server settings from UI
            if (serverIPInput != null && !string.IsNullOrEmpty(serverIPInput.text))
            {
                networkClient.serverIP = serverIPInput.text;
            }
            
            if (serverPortInput != null && int.TryParse(serverPortInput.text, out int port))
            {
                networkClient.serverPort = port;
            }
            
            UpdateStatus("Connecting to server...");
            networkClient.ConnectToServer();
        }
        
        private void OnDisconnectClicked()
        {
            networkClient.Disconnect();
        }
        
        private void OnLoginClicked()
        {
            string username = usernameInput.text.Trim();
            string password = passwordInput.text.Trim();
            
            if (string.IsNullOrEmpty(username))
            {
                UpdateStatus("Please enter username");
                return;
            }
            
            if (string.IsNullOrEmpty(password))
            {
                UpdateStatus("Please enter password");
                return;
            }
            
            UpdateStatus("Logging in...");
            loginButton.interactable = false;
            
            networkClient.SendLogin(username, password);
        }
        
        private void OnConnected()
        {
            UpdateConnectionStatus("Connected");
            UpdateStatus("Connected! You can now login.");
            loginButton.interactable = true;
            connectButton.interactable = false;
            disconnectButton.interactable = true;
        }
        
        private void OnDisconnected()
        {
            UpdateConnectionStatus("Disconnected");
            UpdateStatus("Disconnected from server");
            loginButton.interactable = false;
            connectButton.interactable = true;
            disconnectButton.interactable = false;
            
            // Return to login panel if we were on character selection
            if (isLoggedIn)
            {
                isLoggedIn = false;
                ShowLoginPanel();
            }
        }
        
        private void OnConnectionError(string error)
        {
            UpdateConnectionStatus("Connection Error");
            UpdateStatus($"Connection failed: {error}");
            connectButton.interactable = true;
        }
        
        private void OnPacketReceived(Google.Protobuf.IMessage packet)
        {
            // Handle specific packets here
            switch (packet)
            {
                case Network.GCLoginSuccessPacket loginSuccess:
                    OnLoginSuccess(loginSuccess);
                    break;
                    
                case Network.GCLoginFailurePacket loginFailure:
                    OnLoginFailure(loginFailure);
                    break;
                    
                case Network.GCEmpirePacket empirePacket:
                    OnEmpireSelected(empirePacket);
                    break;
            }
        }
        
        private void OnLoginSuccess(Network.GCLoginSuccessPacket packet)
        {
            isLoggedIn = true;
            UpdateStatus("Login successful! Select a character.");
            ShowCharacterSelection(packet);
        }
        
        private void OnLoginFailure(Network.GCLoginFailurePacket packet)
        {
            string errorMessage = packet.Status.ToStringUtf8();
            UpdateStatus($"Login failed: {errorMessage}");
            loginButton.interactable = true;
        }
        
        private void OnEmpireSelected(Network.GCEmpirePacket packet)
        {
            UpdateStatus($"Empire selected: {packet.Empire}");
        }
        
        private void ShowLoginPanel()
        {
            if (loginPanel != null) loginPanel.SetActive(true);
            if (characterSelectionPanel != null) characterSelectionPanel.SetActive(false);
        }
        
        private void ShowCharacterSelection(Network.GCLoginSuccessPacket packet)
        {
            if (loginPanel != null) loginPanel.SetActive(false);
            if (characterSelectionPanel != null) characterSelectionPanel.SetActive(true);
            
            // Clear existing character buttons
            if (characterListParent != null)
            {
                foreach (Transform child in characterListParent)
                {
                    Destroy(child.gameObject);
                }
                
                // Create character buttons
                for (int i = 0; i < packet.Players.Count; i++)
                {
                    var character = packet.Players[i];
                    CreateCharacterButton(character, i);
                }
                
                // Add "Create Character" button if there are empty slots
                if (packet.Players.Count < 4) // Assuming max 4 characters
                {
                    CreateNewCharacterButton();
                }
            }
        }
        
        private void CreateCharacterButton(Network.TSimplePlayer character, int index)
        {
            if (characterButtonPrefab == null || characterListParent == null) return;
            
            GameObject buttonObj = Instantiate(characterButtonPrefab, characterListParent);
            Button button = buttonObj.GetComponent<Button>();
            TMP_Text buttonText = buttonObj.GetComponentInChildren<TMP_Text>();
            
            if (buttonText != null)
            {
                string charName = character.Name.ToStringUtf8();
                buttonText.text = $"{charName}\nLevel {character.Level}\n{GetJobName(character.Job)}";
            }
            
            if (button != null)
            {
                int characterIndex = index;
                button.onClick.AddListener(() => OnCharacterSelected(characterIndex));
            }
        }
        
        private void CreateNewCharacterButton()
        {
            if (characterButtonPrefab == null || characterListParent == null) return;
            
            GameObject buttonObj = Instantiate(characterButtonPrefab, characterListParent);
            Button button = buttonObj.GetComponent<Button>();
            TMP_Text buttonText = buttonObj.GetComponentInChildren<TMP_Text>();
            
            if (buttonText != null)
            {
                buttonText.text = "Create New\nCharacter";
            }
            
            if (button != null)
            {
                button.onClick.AddListener(OnCreateCharacterClicked);
            }
        }
        
        private void OnCharacterSelected(int index)
        {
            UpdateStatus($"Selecting character at slot {index}...");
            networkClient.SendSelectCharacter((byte)index);
        }
        
        private void OnCreateCharacterClicked()
        {
            UpdateStatus("Character creation not implemented yet");
            // TODO: Implement character creation UI
        }
        
        private string GetJobName(uint jobId)
        {
            switch (jobId)
            {
                case 0: return "Warrior";
                case 1: return "Ninja";
                case 2: return "Sura";
                case 3: return "Shaman";
                default: return "Unknown";
            }
        }
        
        private void UpdateStatus(string message)
        {
            if (statusText != null)
            {
                statusText.text = message;
                Debug.Log($"[LoginUI] {message}");
            }
        }
        
        private void UpdateConnectionStatus(string status)
        {
            if (connectionStatusText != null)
            {
                connectionStatusText.text = $"Status: {status}";
                
                // Color coding
                switch (status.ToLower())
                {
                    case "connected":
                        connectionStatusText.color = Color.green;
                        break;
                    case "disconnected":
                        connectionStatusText.color = Color.red;
                        break;
                    default:
                        connectionStatusText.color = Color.yellow;
                        break;
                }
            }
        }
        
        // Coroutine to auto-clear status messages
        private void ClearStatusAfterDelay(float delay = 5f)
        {
            StartCoroutine(ClearStatusCoroutine(delay));
        }
        
        private IEnumerator ClearStatusCoroutine(float delay)
        {
            yield return new WaitForSeconds(delay);
            UpdateStatus("");
        }
    }
}