// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class DGGuildMoneyChangePacket : IMessage<DGGuildMoneyChangePacket>
    {
        private static readonly MessageParser<DGGuildMoneyChangePacket> _parser = new MessageParser<DGGuildMoneyChangePacket>(() => new DGGuildMoneyChangePacket());
        
        public static MessageParser<DGGuildMoneyChangePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public DGGuildMoneyChangePacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint guild_id_;
        public uint GuildId
        {
            get { return guild_id_; }
            set { guild_id_ = value; }
        }

        private int total_gold_;
        public int TotalGold
        {
            get { return total_gold_; }
            set { total_gold_ = value; }
        }

        public DGGuildMoneyChangePacket Clone() { return new DGGuildMoneyChangePacket(this); }

        public DGGuildMoneyChangePacket(DGGuildMoneyChangePacket other) : this()
        {
            guild_id_ = other.guild_id_;
            total_gold_ = other.total_gold_;
        }

        public override bool Equals(object other) { return Equals(other as DGGuildMoneyChangePacket); }
        
        public bool Equals(DGGuildMoneyChangePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(DGGuildMoneyChangePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
