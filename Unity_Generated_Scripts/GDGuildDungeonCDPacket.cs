// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GDGuildDungeonCDPacket : IMessage<GDGuildDungeonCDPacket>
    {
        private static readonly MessageParser<GDGuildDungeonCDPacket> _parser = new MessageParser<GDGuildDungeonCDPacket>(() => new GDGuildDungeonCDPacket());
        
        public static MessageParser<GDGuildDungeonCDPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GDGuildDungeonCDPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint guild_id_;
        public uint GuildId
        {
            get { return guild_id_; }
            set { guild_id_ = value; }
        }

        private uint time_;
        public uint Time
        {
            get { return time_; }
            set { time_ = value; }
        }

        public GDGuildDungeonCDPacket Clone() { return new GDGuildDungeonCDPacket(this); }

        public GDGuildDungeonCDPacket(GDGuildDungeonCDPacket other) : this()
        {
            guild_id_ = other.guild_id_;
            time_ = other.time_;
        }

        public override bool Equals(object other) { return Equals(other as GDGuildDungeonCDPacket); }
        
        public bool Equals(GDGuildDungeonCDPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GDGuildDungeonCDPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
