// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GDGuildWarBetPacket : IMessage<GDGuildWarBetPacket>
    {
        private static readonly MessageParser<GDGuildWarBetPacket> _parser = new MessageParser<GDGuildWarBetPacket>(() => new GDGuildWarBetPacket());
        
        public static MessageParser<GDGuildWarBetPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GDGuildWarBetPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint war_id_;
        public uint WarId
        {
            get { return war_id_; }
            set { war_id_ = value; }
        }

        private Google.Protobuf.ByteString login_;
        public Google.Protobuf.ByteString Login
        {
            get { return login_; }
            set { login_ = value; }
        }

        private uint gold_;
        public uint Gold
        {
            get { return gold_; }
            set { gold_ = value; }
        }

        private uint guild_id_;
        public uint GuildId
        {
            get { return guild_id_; }
            set { guild_id_ = value; }
        }

        public GDGuildWarBetPacket Clone() { return new GDGuildWarBetPacket(this); }

        public GDGuildWarBetPacket(GDGuildWarBetPacket other) : this()
        {
            war_id_ = other.war_id_;
            login_ = other.login_;
            gold_ = other.gold_;
            guild_id_ = other.guild_id_;
        }

        public override bool Equals(object other) { return Equals(other as GDGuildWarBetPacket); }
        
        public bool Equals(GDGuildWarBetPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GDGuildWarBetPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
