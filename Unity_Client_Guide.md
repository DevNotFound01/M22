# Unity Client Guide for Protobuf Server

## 📋 **Proje Analizi**

### **Mevcut Sunucu Mimarisi**
Analize dayanarak, mevcut sunucunuz şu özelliklere sahip:

- **Protocol**: Google Protocol Buffers (Protobuf v3)
- **Language**: C++ 
- **Network**: TCP Socket Connection
- **Packet Structure**: 
  ```cpp
  struct TPacketHeader {
      uint16_t header;  // Packet ID (2 bytes)
      uint32_t size;    // Packet Size (4 bytes)
  }
  ```

### **Packet Types**
- **CG Packets** (`cg_packets.proto`) - Client to Game Server
- **GC Packets** (`gc_packets.proto`) - Game Server to Client  
- **DG/GD Packets** - Database communication
- **Data Types** (`data.proto`) - Shared data structures

---

## 🛠️ **Unity Client Geliştirme Adımları**

### **1. Unity Projesi Kurulumu**

#### **Gereksinimler:**
- Unity 2021.3 LTS veya üzeri
- .NET Framework 4.x veya .NET Standard 2.1
- Google.Protobuf NuGet paketi

#### **Proje Oluşturma:**
```bash
# Unity Hub'dan yeni 3D proje oluşturun
# Project Settings > Player > Configuration:
# - Scripting Backend: Mono
# - Api Compatibility Level: .NET Framework
```

### **2. Protobuf Entegrasyonu**

#### **A. NuGet Package Manager Kurulumu**
```json
// Packages/manifest.json dosyasına ekleyin
{
  "dependencies": {
    "com.google.protobuf": "3.21.12"
  }
}
```

#### **B. Manuel Kurulum (Alternatif)**
1. [Protobuf C# Releases](https://github.com/protocolbuffers/protobuf/releases) adresinden indirin
2. `Google.Protobuf.dll` dosyasını `Assets/Plugins/` klasörüne kopyalayın

### **3. Proto Dosyalarından C# Kodları Oluşturma**

#### **Proto Compiler Kurulumu:**
```bash
# Windows için protoc.exe indirin (proje içinde zaten mevcut)
# Veya şu adresten indirin: https://github.com/protocolbuffers/protobuf/releases
```

#### **C# Kod Üretimi:**
```bash
# Ana dizinde bu komutları çalıştırın:
cd ProjectA-main/protobuf

# CG Packets (Client to Game)
protoc.exe --csharp_out=../Unity_Client/Assets/Scripts/Network/Generated cg_packets.proto

# GC Packets (Game to Client) 
protoc.exe --csharp_out=../Unity_Client/Assets/Scripts/Network/Generated gc_packets.proto

# Data Types
protoc.exe --csharp_out=../Unity_Client/Assets/Scripts/Network/Generated data.proto data_player.proto data_item.proto data_pet.proto
```

### **4. Network Manager Implementation**

#### **Packet Header Structure:**
```csharp
// Assets/Scripts/Network/PacketHeader.cs
using System;
using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct PacketHeader
{
    public ushort header;  // Packet ID
    public uint size;      // Packet size including header
    
    public PacketHeader(ushort packetId, uint packetSize)
    {
        header = packetId;
        size = packetSize;
    }
}
```

#### **Network Client:**
```csharp
// Assets/Scripts/Network/NetworkClient.cs
using System;
using System.Net.Sockets;
using System.Threading.Tasks;
using Google.Protobuf;
using UnityEngine;
using Network; // Generated protobuf namespace

public class NetworkClient : MonoBehaviour
{
    [Header("Connection Settings")]
    public string serverIP = "127.0.0.1";
    public int serverPort = 13001; // Oyun sunucusu portu
    
    private TcpClient tcpClient;
    private NetworkStream networkStream;
    private bool isConnected = false;
    
    // Events
    public event Action OnConnected;
    public event Action OnDisconnected;
    public event Action<IMessage> OnPacketReceived;
    
    private void Start()
    {
        ConnectToServer();
    }
    
    public async void ConnectToServer()
    {
        try
        {
            tcpClient = new TcpClient();
            await tcpClient.ConnectAsync(serverIP, serverPort);
            networkStream = tcpClient.GetStream();
            isConnected = true;
            
            Debug.Log($"Connected to server: {serverIP}:{serverPort}");
            OnConnected?.Invoke();
            
            // Start receiving packets
            ReceivePackets();
        }
        catch (Exception e)
        {
            Debug.LogError($"Connection failed: {e.Message}");
        }
    }
    
    public void SendPacket<T>(ushort packetId, T packet) where T : IMessage
    {
        if (!isConnected || networkStream == null) return;
        
        try
        {
            byte[] packetData = packet.ToByteArray();
            PacketHeader header = new PacketHeader(packetId, (uint)(6 + packetData.Length));
            
            // Convert header to bytes
            byte[] headerBytes = StructToBytes(header);
            
            // Send header + packet data
            networkStream.Write(headerBytes, 0, headerBytes.Length);
            networkStream.Write(packetData, 0, packetData.Length);
            networkStream.Flush();
            
            Debug.Log($"Sent packet ID: {packetId}, Size: {packetData.Length}");
        }
        catch (Exception e)
        {
            Debug.LogError($"Send packet error: {e.Message}");
        }
    }
    
    private async void ReceivePackets()
    {
        byte[] headerBuffer = new byte[6]; // PacketHeader size
        
        while (isConnected && tcpClient.Connected)
        {
            try
            {
                // Read packet header
                int headerBytesRead = await networkStream.ReadAsync(headerBuffer, 0, 6);
                if (headerBytesRead != 6) break;
                
                PacketHeader header = BytesToStruct<PacketHeader>(headerBuffer);
                
                // Read packet data
                int dataSize = (int)header.size - 6;
                if (dataSize > 0)
                {
                    byte[] dataBuffer = new byte[dataSize];
                    int dataBytesRead = await networkStream.ReadAsync(dataBuffer, 0, dataSize);
                    
                    if (dataBytesRead == dataSize)
                    {
                        ProcessPacket(header.header, dataBuffer);
                    }
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"Receive error: {e.Message}");
                break;
            }
        }
        
        Disconnect();
    }
    
    private void ProcessPacket(ushort packetId, byte[] data)
    {
        try
        {
            IMessage packet = PacketFactory.CreatePacket(packetId, data);
            if (packet != null)
            {
                OnPacketReceived?.Invoke(packet);
                Debug.Log($"Received packet ID: {packetId}");
            }
        }
        catch (Exception e)
        {
            Debug.LogError($"Process packet error: {e.Message}");
        }
    }
    
    public void Disconnect()
    {
        isConnected = false;
        networkStream?.Close();
        tcpClient?.Close();
        OnDisconnected?.Invoke();
        Debug.Log("Disconnected from server");
    }
    
    private void OnDestroy()
    {
        Disconnect();
    }
    
    // Helper methods for struct serialization
    private byte[] StructToBytes<T>(T str) where T : struct
    {
        int size = Marshal.SizeOf(str);
        byte[] arr = new byte[size];
        IntPtr ptr = Marshal.AllocHGlobal(size);
        Marshal.StructureToPtr(str, ptr, true);
        Marshal.Copy(ptr, arr, 0, size);
        Marshal.FreeHGlobal(ptr);
        return arr;
    }
    
    private T BytesToStruct<T>(byte[] arr) where T : struct
    {
        T str = default(T);
        int size = Marshal.SizeOf(str);
        IntPtr ptr = Marshal.AllocHGlobal(size);
        Marshal.Copy(arr, 0, ptr, size);
        str = (T)Marshal.PtrToStructure(ptr, str.GetType());
        Marshal.FreeHGlobal(ptr);
        return str;
    }
}
```

#### **Packet Factory:**
```csharp
// Assets/Scripts/Network/PacketFactory.cs
using Google.Protobuf;
using Network; // Generated protobuf namespace

public static class PacketFactory
{
    public static IMessage CreatePacket(ushort packetId, byte[] data)
    {
        switch (packetId)
        {
            // GC Packets (Server to Client)
            case 1: // Example packet ID
                return GCLoginSuccessPacket.Parser.ParseFrom(data);
            case 2:
                return GCEmpirePacket.Parser.ParseFrom(data);
            // Add more packet types here...
            
            default:
                UnityEngine.Debug.LogWarning($"Unknown packet ID: {packetId}");
                return null;
        }
    }
}
```

### **5. Packet Handlers**

#### **Login Handler:**
```csharp
// Assets/Scripts/Network/Handlers/LoginHandler.cs
using UnityEngine;
using Network;

public class LoginHandler : MonoBehaviour
{
    private NetworkClient networkClient;
    
    private void Start()
    {
        networkClient = FindObjectOfType<NetworkClient>();
        networkClient.OnConnected += OnConnected;
        networkClient.OnPacketReceived += OnPacketReceived;
    }
    
    private void OnConnected()
    {
        // Send handshake packet
        SendHandshake();
    }
    
    private void SendHandshake()
    {
        var handshake = new CGHandshakePacket
        {
            Handshake = 0x12345678, // Example handshake value
            Time = (uint)System.DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
            Delta = 0,
            CryptData = Google.Protobuf.ByteString.Empty
        };
        
        networkClient.SendPacket(1, handshake); // Assuming packet ID 1 for handshake
    }
    
    private void SendLogin(string username, string password)
    {
        var loginPacket = new CGAuthLoginPacket
        {
            Login = Google.Protobuf.ByteString.CopyFromUtf8(username),
            Passwd = Google.Protobuf.ByteString.CopyFromUtf8(password),
            Version = 1,
            Language = 0
        };
        
        networkClient.SendPacket(2, loginPacket); // Assuming packet ID 2 for login
    }
    
    private void OnPacketReceived(IMessage packet)
    {
        switch (packet)
        {
            case GCLoginSuccessPacket loginSuccess:
                HandleLoginSuccess(loginSuccess);
                break;
            case GCLoginFailurePacket loginFailure:
                HandleLoginFailure(loginFailure);
                break;
        }
    }
    
    private void HandleLoginSuccess(GCLoginSuccessPacket packet)
    {
        Debug.Log("Login successful!");
        // Process player data, move to character selection, etc.
    }
    
    private void HandleLoginFailure(GCLoginFailurePacket packet)
    {
        Debug.LogError($"Login failed: {packet.Status}");
    }
}
```

### **6. UI Integration**

#### **Login UI:**
```csharp
// Assets/Scripts/UI/LoginUI.cs
using UnityEngine;
using UnityEngine.UI;

public class LoginUI : MonoBehaviour
{
    [Header("UI Elements")]
    public InputField usernameInput;
    public InputField passwordInput;
    public Button loginButton;
    public Text statusText;
    
    private LoginHandler loginHandler;
    
    private void Start()
    {
        loginHandler = FindObjectOfType<LoginHandler>();
        loginButton.onClick.AddListener(OnLoginClicked);
    }
    
    private void OnLoginClicked()
    {
        string username = usernameInput.text;
        string password = passwordInput.text;
        
        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
        {
            statusText.text = "Please enter username and password";
            return;
        }
        
        statusText.text = "Connecting...";
        // loginHandler.SendLogin(username, password);
    }
}
```

---

## 🔧 **Konfigürasyon ve Test**

### **Network Settings**
Sunucu konfigürasyonunu kontrol edin:
- Game server port (genellikle 13001)
- Auth server port (genellikle 11002)
- Database server ayarları

### **Test Adımları**
1. Sunucuyu çalıştırın
2. Unity'de Play butonuna basın
3. Connection loglarını kontrol edin
4. Packet gönderimi/alımını test edin

### **Debug ve Troubleshooting**
```csharp
// Debug packet contents
public void DebugPacket(IMessage packet)
{
    Debug.Log($"Packet Type: {packet.GetType().Name}");
    Debug.Log($"Packet Content: {packet}");
}
```

---

## 🚀 **Gelişmiş Özellikler**

### **Asynchronous Operations**
```csharp
// Async packet sending
public async Task<bool> SendPacketAsync<T>(ushort packetId, T packet) where T : IMessage
{
    // Implementation...
}
```

### **Connection Retry Logic**
```csharp
private async void ReconnectLoop()
{
    while (!isConnected)
    {
        try
        {
            await ConnectToServer();
        }
        catch
        {
            await Task.Delay(5000); // Wait 5 seconds before retry
        }
    }
}
```

### **Packet Encryption** (Eğer sunucu destekliyorsa)
```csharp
private byte[] EncryptPacket(byte[] data)
{
    // Implementation depends on server encryption method
    return data;
}
```

Bu rehber, mevcut Protobuf tabanlı sunucunuza bağlanabilen tam işlevsel bir Unity client oluşturmanız için gereken tüm adımları içerir.