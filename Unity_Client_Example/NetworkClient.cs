using System;
using System.Net.Sockets;
using System.Threading.Tasks;
using System.Runtime.InteropServices;
using Google.Protobuf;
using UnityEngine;
using Network; // Generated protobuf namespace

namespace GameClient
{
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

    public class NetworkClient : MonoBehaviour
    {
        [Header("Connection Settings")]
        public string serverIP = "127.0.0.1";
        public int serverPort = 13001; // Game server port
        public bool autoConnect = true;
        public float reconnectDelay = 5.0f;
        
        [Header("Debug")]
        public bool debugPackets = true;
        
        private TcpClient tcpClient;
        private NetworkStream networkStream;
        private bool isConnected = false;
        private bool isConnecting = false;
        private bool shouldReconnect = true;
        
        // Events
        public event Action OnConnected;
        public event Action OnDisconnected;
        public event Action<IMessage> OnPacketReceived;
        public event Action<string> OnConnectionError;
        
        // Packet handlers
        private PacketHandlerManager packetHandlers;
        
        private void Awake()
        {
            packetHandlers = new PacketHandlerManager();
            RegisterPacketHandlers();
        }
        
        private void Start()
        {
            if (autoConnect)
            {
                ConnectToServer();
            }
        }
        
        private void RegisterPacketHandlers()
        {
            // Register login related packets
            packetHandlers.RegisterHandler<GCLoginSuccessPacket>(HandleLoginSuccess);
            packetHandlers.RegisterHandler<GCLoginFailurePacket>(HandleLoginFailure);
            packetHandlers.RegisterHandler<GCHandshakePacket>(HandleHandshake);
            packetHandlers.RegisterHandler<GCTimePacket>(HandleTimeSync);
            packetHandlers.RegisterHandler<GCEmpirePacket>(HandleEmpire);
            
            // Add more handlers as needed...
        }
        
        public async void ConnectToServer()
        {
            if (isConnecting || isConnected) return;
            
            isConnecting = true;
            
            try
            {
                Debug.Log($"Connecting to server: {serverIP}:{serverPort}");
                
                tcpClient = new TcpClient();
                await tcpClient.ConnectAsync(serverIP, serverPort);
                networkStream = tcpClient.GetStream();
                isConnected = true;
                isConnecting = false;
                
                Debug.Log("Successfully connected to server!");
                OnConnected?.Invoke();
                
                // Start receiving packets
                _ = ReceivePacketsAsync();
                
                // Send initial handshake
                SendHandshake();
            }
            catch (Exception e)
            {
                isConnecting = false;
                Debug.LogError($"Connection failed: {e.Message}");
                OnConnectionError?.Invoke(e.Message);
                
                if (shouldReconnect)
                {
                    await Task.Delay((int)(reconnectDelay * 1000));
                    if (shouldReconnect) ConnectToServer();
                }
            }
        }
        
        public void SendPacket<T>(ushort packetId, T packet) where T : IMessage
        {
            if (!isConnected || networkStream == null)
            {
                Debug.LogWarning("Cannot send packet: not connected to server");
                return;
            }
            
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
                
                if (debugPackets)
                {
                    Debug.Log($"[SEND] Packet ID: {packetId}, Size: {packetData.Length} bytes");
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"Send packet error: {e.Message}");
                Disconnect();
            }
        }
        
        private async Task ReceivePacketsAsync()
        {
            byte[] headerBuffer = new byte[6]; // PacketHeader size
            
            while (isConnected && tcpClient?.Connected == true)
            {
                try
                {
                    // Read packet header
                    int headerBytesRead = 0;
                    while (headerBytesRead < 6)
                    {
                        int bytesRead = await networkStream.ReadAsync(
                            headerBuffer, headerBytesRead, 6 - headerBytesRead);
                        if (bytesRead == 0) break;
                        headerBytesRead += bytesRead;
                    }
                    
                    if (headerBytesRead != 6) break;
                    
                    PacketHeader header = BytesToStruct<PacketHeader>(headerBuffer);
                    
                    // Read packet data
                    int dataSize = (int)header.size - 6;
                    if (dataSize > 0)
                    {
                        byte[] dataBuffer = new byte[dataSize];
                        int dataBytesRead = 0;
                        
                        while (dataBytesRead < dataSize)
                        {
                            int bytesRead = await networkStream.ReadAsync(
                                dataBuffer, dataBytesRead, dataSize - dataBytesRead);
                            if (bytesRead == 0) break;
                            dataBytesRead += bytesRead;
                        }
                        
                        if (dataBytesRead == dataSize)
                        {
                            ProcessPacket(header.header, dataBuffer);
                        }
                    }
                    else
                    {
                        // Packet with only header
                        ProcessPacket(header.header, new byte[0]);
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
                if (debugPackets)
                {
                    Debug.Log($"[RECV] Packet ID: {packetId}, Size: {data.Length} bytes");
                }
                
                IMessage packet = PacketFactory.CreatePacket(packetId, data);
                if (packet != null)
                {
                    OnPacketReceived?.Invoke(packet);
                    packetHandlers.HandlePacket(packet);
                }
                else
                {
                    Debug.LogWarning($"Unknown packet ID: {packetId}");
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"Process packet error: {e.Message}");
            }
        }
        
        public void Disconnect()
        {
            if (!isConnected) return;
            
            isConnected = false;
            shouldReconnect = false;
            
            try
            {
                networkStream?.Close();
                tcpClient?.Close();
            }
            catch (Exception e)
            {
                Debug.LogError($"Disconnect error: {e.Message}");
            }
            
            OnDisconnected?.Invoke();
            Debug.Log("Disconnected from server");
        }
        
        private void OnDestroy()
        {
            Disconnect();
        }
        
        private void OnApplicationPause(bool pauseStatus)
        {
            if (pauseStatus && isConnected)
            {
                Disconnect();
            }
        }
        
        #region Packet Sending Methods
        
        private void SendHandshake()
        {
            var handshake = new CGHandshakePacket
            {
                Handshake = 0x12345678,
                Time = (uint)DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
                Delta = 0,
                CryptData = ByteString.Empty
            };
            
            SendPacket(1, handshake); // HEADER_CG_HANDSHAKE
        }
        
        public void SendLogin(string username, string password)
        {
            var loginPacket = new CGAuthLoginPacket
            {
                Login = ByteString.CopyFromUtf8(username),
                Passwd = ByteString.CopyFromUtf8(password),
                Version = 2023100400, // Client version
                Language = 0,
                Hwid = ByteString.CopyFromUtf8(SystemInfo.deviceUniqueIdentifier),
                PcName = ByteString.CopyFromUtf8(SystemInfo.deviceName),
                UserName = ByteString.CopyFromUtf8(Environment.UserName)
            };
            
            loginPacket.ClientKeys.Add(0x12345678); // Example client key
            
            SendPacket(2, loginPacket); // HEADER_CG_LOGIN
        }
        
        public void SendSelectEmpire(byte empire)
        {
            var empirePacket = new CGEmpirePacket
            {
                Empire = empire
            };
            
            SendPacket(3, empirePacket); // HEADER_CG_EMPIRE
        }
        
        public void SendCreateCharacter(string name, byte job, byte appearance)
        {
            var createPacket = new CGPlayerCreatePacket
            {
                Name = ByteString.CopyFromUtf8(name),
                Job = job,
                Shape = appearance
            };
            
            SendPacket(4, createPacket); // HEADER_CG_PLAYER_CREATE
        }
        
        public void SendSelectCharacter(byte slot)
        {
            var selectPacket = new CGPlayerSelectPacket
            {
                Index = slot
            };
            
            SendPacket(5, selectPacket); // HEADER_CG_PLAYER_SELECT
        }
        
        #endregion
        
        #region Packet Handlers
        
        private void HandleLoginSuccess(GCLoginSuccessPacket packet)
        {
            Debug.Log("Login successful! Character list received.");
            Debug.Log($"Number of characters: {packet.Players.Count}");
            
            foreach (var player in packet.Players)
            {
                Debug.Log($"Character: {player.Name.ToStringUtf8()}, Level: {player.Level}");
            }
        }
        
        private void HandleLoginFailure(GCLoginFailurePacket packet)
        {
            string status = packet.Status.ToStringUtf8();
            Debug.LogError($"Login failed: {status}");
        }
        
        private void HandleHandshake(GCHandshakePacket packet)
        {
            Debug.Log($"Handshake received: {packet.Handshake:X8}");
        }
        
        private void HandleTimeSync(GCTimePacket packet)
        {
            Debug.Log($"Server time: {packet.Time}");
        }
        
        private void HandleEmpire(GCEmpirePacket packet)
        {
            Debug.Log($"Empire set to: {packet.Empire}");
        }
        
        #endregion
        
        #region Helper Methods
        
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
        
        #endregion
    }
}