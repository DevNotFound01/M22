using Google.Protobuf;
using UnityEngine;
using Network; // Generated protobuf namespace

namespace GameClient
{
    /// <summary>
    /// Factory class for creating protobuf packets from raw data
    /// </summary>
    public static class PacketFactory
    {
        // Packet ID constants - these should match the server's packet IDs
        public const ushort HEADER_GC_HANDSHAKE = 1;
        public const ushort HEADER_GC_TIME = 2;
        public const ushort HEADER_GC_EMPIRE = 3;
        public const ushort HEADER_GC_LOGIN_SUCCESS = 4;
        public const ushort HEADER_GC_LOGIN_FAILURE = 5;
        public const ushort HEADER_GC_PHASE = 6;
        public const ushort HEADER_GC_CHANNEL = 7;
        public const ushort HEADER_GC_MAIN_CHARACTER = 8;
        public const ushort HEADER_GC_CHARACTER_ADD = 9;
        public const ushort HEADER_GC_CHARACTER_DELETE = 10;
        public const ushort HEADER_GC_CHAT = 11;
        public const ushort HEADER_GC_WHISPER = 12;
        public const ushort HEADER_GC_MOVE = 13;
        public const ushort HEADER_GC_SYNC_POSITION = 14;
        public const ushort HEADER_GC_WARP = 15;
        public const ushort HEADER_GC_POINTS = 16;
        public const ushort HEADER_GC_POINT_CHANGE = 17;
        public const ushort HEADER_GC_SKILL_LEVEL = 18;
        public const ushort HEADER_GC_ITEM_SET = 19;
        public const ushort HEADER_GC_ITEM_UPDATE = 20;
        
        // Client to Game packet IDs
        public const ushort HEADER_CG_HANDSHAKE = 1;
        public const ushort HEADER_CG_LOGIN = 2;
        public const ushort HEADER_CG_EMPIRE = 3;
        public const ushort HEADER_CG_PLAYER_CREATE = 4;
        public const ushort HEADER_CG_PLAYER_SELECT = 5;
        public const ushort HEADER_CG_CHAT = 6;
        public const ushort HEADER_CG_MOVE = 7;
        public const ushort HEADER_CG_ATTACK = 8;
        public const ushort HEADER_CG_USE_SKILL = 9;
        public const ushort HEADER_CG_ITEM_USE = 10;
        
        /// <summary>
        /// Creates a protobuf packet from raw data based on packet ID
        /// </summary>
        /// <param name="packetId">The packet identifier</param>
        /// <param name="data">Raw packet data</param>
        /// <returns>Parsed protobuf message or null if unknown packet type</returns>
        public static IMessage CreatePacket(ushort packetId, byte[] data)
        {
            try
            {
                switch (packetId)
                {
                    // Login and Authentication Packets
                    case HEADER_GC_HANDSHAKE:
                        return data.Length > 0 ? GCHandshakePacket.Parser.ParseFrom(data) : new GCHandshakePacket();
                    
                    case HEADER_GC_TIME:
                        return data.Length > 0 ? GCTimePacket.Parser.ParseFrom(data) : new GCTimePacket();
                    
                    case HEADER_GC_LOGIN_SUCCESS:
                        return data.Length > 0 ? GCLoginSuccessPacket.Parser.ParseFrom(data) : new GCLoginSuccessPacket();
                    
                    case HEADER_GC_LOGIN_FAILURE:
                        return data.Length > 0 ? GCLoginFailurePacket.Parser.ParseFrom(data) : new GCLoginFailurePacket();
                    
                    case HEADER_GC_EMPIRE:
                        return data.Length > 0 ? GCEmpirePacket.Parser.ParseFrom(data) : new GCEmpirePacket();
                    
                    case HEADER_GC_PHASE:
                        return data.Length > 0 ? GCPhasePacket.Parser.ParseFrom(data) : new GCPhasePacket();
                    
                    case HEADER_GC_CHANNEL:
                        return data.Length > 0 ? GCChannelPacket.Parser.ParseFrom(data) : new GCChannelPacket();
                    
                    // Character Packets
                    case HEADER_GC_MAIN_CHARACTER:
                        return data.Length > 0 ? GCMainCharacterPacket.Parser.ParseFrom(data) : new GCMainCharacterPacket();
                    
                    case HEADER_GC_CHARACTER_ADD:
                        return data.Length > 0 ? GCCharacterAddPacket.Parser.ParseFrom(data) : new GCCharacterAddPacket();
                    
                    case HEADER_GC_CHARACTER_DELETE:
                        return data.Length > 0 ? GCCharacterDeletePacket.Parser.ParseFrom(data) : new GCCharacterDeletePacket();
                    
                    // Communication Packets
                    case HEADER_GC_CHAT:
                        return data.Length > 0 ? GCChatPacket.Parser.ParseFrom(data) : new GCChatPacket();
                    
                    case HEADER_GC_WHISPER:
                        return data.Length > 0 ? GCWhisperPacket.Parser.ParseFrom(data) : new GCWhisperPacket();
                    
                    // Movement Packets
                    case HEADER_GC_MOVE:
                        return data.Length > 0 ? GCMovePacket.Parser.ParseFrom(data) : new GCMovePacket();
                    
                    case HEADER_GC_SYNC_POSITION:
                        return data.Length > 0 ? GCSyncPositionPacket.Parser.ParseFrom(data) : new GCSyncPositionPacket();
                    
                    case HEADER_GC_WARP:
                        return data.Length > 0 ? GCWarpPacket.Parser.ParseFrom(data) : new GCWarpPacket();
                    
                    // Status Packets
                    case HEADER_GC_POINTS:
                        return data.Length > 0 ? GCPointsPacket.Parser.ParseFrom(data) : new GCPointsPacket();
                    
                    case HEADER_GC_POINT_CHANGE:
                        return data.Length > 0 ? GCPointChangePacket.Parser.ParseFrom(data) : new GCPointChangePacket();
                    
                    case HEADER_GC_SKILL_LEVEL:
                        return data.Length > 0 ? GCSkillLevelPacket.Parser.ParseFrom(data) : new GCSkillLevelPacket();
                    
                    // Item Packets
                    case HEADER_GC_ITEM_SET:
                        return data.Length > 0 ? GCItemSetPacket.Parser.ParseFrom(data) : new GCItemSetPacket();
                    
                    case HEADER_GC_ITEM_UPDATE:
                        return data.Length > 0 ? GCItemUpdatePacket.Parser.ParseFrom(data) : new GCItemUpdatePacket();
                    
                    // Add more packet types as needed...
                    
                    default:
                        Debug.LogWarning($"Unknown packet ID: {packetId} (0x{packetId:X4})");
                        return null;
                }
            }
            catch (System.Exception e)
            {
                Debug.LogError($"Error parsing packet ID {packetId}: {e.Message}");
                return null;
            }
        }
        
        /// <summary>
        /// Gets the packet name for logging purposes
        /// </summary>
        /// <param name="packetId">The packet identifier</param>
        /// <returns>Human readable packet name</returns>
        public static string GetPacketName(ushort packetId)
        {
            switch (packetId)
            {
                case HEADER_GC_HANDSHAKE: return "GC_HANDSHAKE";
                case HEADER_GC_TIME: return "GC_TIME";
                case HEADER_GC_LOGIN_SUCCESS: return "GC_LOGIN_SUCCESS";
                case HEADER_GC_LOGIN_FAILURE: return "GC_LOGIN_FAILURE";
                case HEADER_GC_EMPIRE: return "GC_EMPIRE";
                case HEADER_GC_PHASE: return "GC_PHASE";
                case HEADER_GC_CHANNEL: return "GC_CHANNEL";
                case HEADER_GC_MAIN_CHARACTER: return "GC_MAIN_CHARACTER";
                case HEADER_GC_CHARACTER_ADD: return "GC_CHARACTER_ADD";
                case HEADER_GC_CHARACTER_DELETE: return "GC_CHARACTER_DELETE";
                case HEADER_GC_CHAT: return "GC_CHAT";
                case HEADER_GC_WHISPER: return "GC_WHISPER";
                case HEADER_GC_MOVE: return "GC_MOVE";
                case HEADER_GC_SYNC_POSITION: return "GC_SYNC_POSITION";
                case HEADER_GC_WARP: return "GC_WARP";
                case HEADER_GC_POINTS: return "GC_POINTS";
                case HEADER_GC_POINT_CHANGE: return "GC_POINT_CHANGE";
                case HEADER_GC_SKILL_LEVEL: return "GC_SKILL_LEVEL";
                case HEADER_GC_ITEM_SET: return "GC_ITEM_SET";
                case HEADER_GC_ITEM_UPDATE: return "GC_ITEM_UPDATE";
                
                // Client packets
                case HEADER_CG_HANDSHAKE: return "CG_HANDSHAKE";
                case HEADER_CG_LOGIN: return "CG_LOGIN";
                case HEADER_CG_EMPIRE: return "CG_EMPIRE";
                case HEADER_CG_PLAYER_CREATE: return "CG_PLAYER_CREATE";
                case HEADER_CG_PLAYER_SELECT: return "CG_PLAYER_SELECT";
                case HEADER_CG_CHAT: return "CG_CHAT";
                case HEADER_CG_MOVE: return "CG_MOVE";
                case HEADER_CG_ATTACK: return "CG_ATTACK";
                case HEADER_CG_USE_SKILL: return "CG_USE_SKILL";
                case HEADER_CG_ITEM_USE: return "CG_ITEM_USE";
                
                default: return $"UNKNOWN_{packetId:X4}";
            }
        }
        
        /// <summary>
        /// Checks if a packet ID is a known packet type
        /// </summary>
        /// <param name="packetId">The packet identifier</param>
        /// <returns>True if packet is known, false otherwise</returns>
        public static bool IsKnownPacket(ushort packetId)
        {
            return CreatePacket(packetId, new byte[0]) != null;
        }
    }
}