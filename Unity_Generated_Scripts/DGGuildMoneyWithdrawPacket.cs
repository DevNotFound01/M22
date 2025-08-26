// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class DGGuildMoneyWithdrawPacket : IMessage<DGGuildMoneyWithdrawPacket>
    {
        private static readonly MessageParser<DGGuildMoneyWithdrawPacket> _parser = new MessageParser<DGGuildMoneyWithdrawPacket>(() => new DGGuildMoneyWithdrawPacket());
        
        public static MessageParser<DGGuildMoneyWithdrawPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public DGGuildMoneyWithdrawPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint guild_id_;
        public uint GuildId
        {
            get { return guild_id_; }
            set { guild_id_ = value; }
        }

        private int change_gold_;
        public int ChangeGold
        {
            get { return change_gold_; }
            set { change_gold_ = value; }
        }

        public DGGuildMoneyWithdrawPacket Clone() { return new DGGuildMoneyWithdrawPacket(this); }

        public DGGuildMoneyWithdrawPacket(DGGuildMoneyWithdrawPacket other) : this()
        {
            guild_id_ = other.guild_id_;
            change_gold_ = other.change_gold_;
        }

        public override bool Equals(object other) { return Equals(other as DGGuildMoneyWithdrawPacket); }
        
        public bool Equals(DGGuildMoneyWithdrawPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(DGGuildMoneyWithdrawPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
