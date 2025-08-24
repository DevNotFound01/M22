// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GDGuildWithdrawMoneyGiveReplyPacket : IMessage<GDGuildWithdrawMoneyGiveReplyPacket>
    {
        private static readonly MessageParser<GDGuildWithdrawMoneyGiveReplyPacket> _parser = new MessageParser<GDGuildWithdrawMoneyGiveReplyPacket>(() => new GDGuildWithdrawMoneyGiveReplyPacket());
        
        public static MessageParser<GDGuildWithdrawMoneyGiveReplyPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GDGuildWithdrawMoneyGiveReplyPacket() { OnConstruction(); }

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

        private bool give_success_;
        public bool GiveSuccess
        {
            get { return give_success_; }
            set { give_success_ = value; }
        }

        public GDGuildWithdrawMoneyGiveReplyPacket Clone() { return new GDGuildWithdrawMoneyGiveReplyPacket(this); }

        public GDGuildWithdrawMoneyGiveReplyPacket(GDGuildWithdrawMoneyGiveReplyPacket other) : this()
        {
            guild_id_ = other.guild_id_;
            change_gold_ = other.change_gold_;
            give_success_ = other.give_success_;
        }

        public override bool Equals(object other) { return Equals(other as GDGuildWithdrawMoneyGiveReplyPacket); }
        
        public bool Equals(GDGuildWithdrawMoneyGiveReplyPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GDGuildWithdrawMoneyGiveReplyPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
