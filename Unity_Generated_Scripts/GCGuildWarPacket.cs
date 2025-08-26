// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCGuildWarPacket : IMessage<GCGuildWarPacket>
    {
        private static readonly MessageParser<GCGuildWarPacket> _parser = new MessageParser<GCGuildWarPacket>(() => new GCGuildWarPacket());
        
        public static MessageParser<GCGuildWarPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCGuildWarPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint guild_self_;
        public uint GuildSelf
        {
            get { return guild_self_; }
            set { guild_self_ = value; }
        }

        private uint guild_opponent_;
        public uint GuildOpponent
        {
            get { return guild_opponent_; }
            set { guild_opponent_ = value; }
        }

        private uint type_;
        public uint Type
        {
            get { return type_; }
            set { type_ = value; }
        }

        private uint war_state_;
        public uint WarState
        {
            get { return war_state_; }
            set { war_state_ = value; }
        }

        public GCGuildWarPacket Clone() { return new GCGuildWarPacket(this); }

        public GCGuildWarPacket(GCGuildWarPacket other) : this()
        {
            guild_self_ = other.guild_self_;
            guild_opponent_ = other.guild_opponent_;
            type_ = other.type_;
            war_state_ = other.war_state_;
        }

        public override bool Equals(object other) { return Equals(other as GCGuildWarPacket); }
        
        public bool Equals(GCGuildWarPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCGuildWarPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
