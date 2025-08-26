// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GGGuildWarZoneMapIndexPacket : IMessage<GGGuildWarZoneMapIndexPacket>
    {
        private static readonly MessageParser<GGGuildWarZoneMapIndexPacket> _parser = new MessageParser<GGGuildWarZoneMapIndexPacket>(() => new GGGuildWarZoneMapIndexPacket());
        
        public static MessageParser<GGGuildWarZoneMapIndexPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GGGuildWarZoneMapIndexPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint guild_id1_;
        public uint GuildId1
        {
            get { return guild_id1_; }
            set { guild_id1_ = value; }
        }

        private uint guild_id2_;
        public uint GuildId2
        {
            get { return guild_id2_; }
            set { guild_id2_ = value; }
        }

        private uint map_index_;
        public uint MapIndex
        {
            get { return map_index_; }
            set { map_index_ = value; }
        }

        public GGGuildWarZoneMapIndexPacket Clone() { return new GGGuildWarZoneMapIndexPacket(this); }

        public GGGuildWarZoneMapIndexPacket(GGGuildWarZoneMapIndexPacket other) : this()
        {
            guild_id1_ = other.guild_id1_;
            guild_id2_ = other.guild_id2_;
            map_index_ = other.map_index_;
        }

        public override bool Equals(object other) { return Equals(other as GGGuildWarZoneMapIndexPacket); }
        
        public bool Equals(GGGuildWarZoneMapIndexPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GGGuildWarZoneMapIndexPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
