// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GDGuildDungeonPacket : IMessage<GDGuildDungeonPacket>
    {
        private static readonly MessageParser<GDGuildDungeonPacket> _parser = new MessageParser<GDGuildDungeonPacket>(() => new GDGuildDungeonPacket());
        
        public static MessageParser<GDGuildDungeonPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GDGuildDungeonPacket() { OnConstruction(); }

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

        public GDGuildDungeonPacket Clone() { return new GDGuildDungeonPacket(this); }

        public GDGuildDungeonPacket(GDGuildDungeonPacket other) : this()
        {
            guild_id_ = other.guild_id_;
            channel_ = other.channel_;
            map_index_ = other.map_index_;
        }

        public override bool Equals(object other) { return Equals(other as GDGuildDungeonPacket); }
        
        public bool Equals(GDGuildDungeonPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GDGuildDungeonPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
