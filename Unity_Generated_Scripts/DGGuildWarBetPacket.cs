// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class DGGuildWarBetPacket : IMessage<DGGuildWarBetPacket>
    {
        private static readonly MessageParser<DGGuildWarBetPacket> _parser = new MessageParser<DGGuildWarBetPacket>(() => new DGGuildWarBetPacket());
        
        public static MessageParser<DGGuildWarBetPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public DGGuildWarBetPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint id_;
        public uint Id
        {
            get { return id_; }
            set { id_ = value; }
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

        public DGGuildWarBetPacket Clone() { return new DGGuildWarBetPacket(this); }

        public DGGuildWarBetPacket(DGGuildWarBetPacket other) : this()
        {
            id_ = other.id_;
            login_ = other.login_;
            gold_ = other.gold_;
            guild_id_ = other.guild_id_;
        }

        public override bool Equals(object other) { return Equals(other as DGGuildWarBetPacket); }
        
        public bool Equals(DGGuildWarBetPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(DGGuildWarBetPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
