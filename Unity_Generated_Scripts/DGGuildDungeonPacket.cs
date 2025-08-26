// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class DGGuildDungeonPacket : IMessage<DGGuildDungeonPacket>
    {
        private static readonly MessageParser<DGGuildDungeonPacket> _parser = new MessageParser<DGGuildDungeonPacket>(() => new DGGuildDungeonPacket());
        
        public static MessageParser<DGGuildDungeonPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public DGGuildDungeonPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint guild_id_;
        public uint GuildId
        {
            get { return guild_id_; }
            set { guild_id_ = value; }
        }

        private uint channel_;
        public uint Channel
        {
            get { return channel_; }
            set { channel_ = value; }
        }

        private uint map_index_;
        public uint MapIndex
        {
            get { return map_index_; }
            set { map_index_ = value; }
        }

        public DGGuildDungeonPacket Clone() { return new DGGuildDungeonPacket(this); }

        public DGGuildDungeonPacket(DGGuildDungeonPacket other) : this()
        {
            guild_id_ = other.guild_id_;
            channel_ = other.channel_;
            map_index_ = other.map_index_;
        }

        public override bool Equals(object other) { return Equals(other as DGGuildDungeonPacket); }
        
        public bool Equals(DGGuildDungeonPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(DGGuildDungeonPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
