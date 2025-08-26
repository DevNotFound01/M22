// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GDGuildDepositMoneyPacket : IMessage<GDGuildDepositMoneyPacket>
    {
        private static readonly MessageParser<GDGuildDepositMoneyPacket> _parser = new MessageParser<GDGuildDepositMoneyPacket>(() => new GDGuildDepositMoneyPacket());
        
        public static MessageParser<GDGuildDepositMoneyPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GDGuildDepositMoneyPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint guild_id_;
        public uint GuildId
        {
            get { return guild_id_; }
            set { guild_id_ = value; }
        }

        private int gold_;
        public int Gold
        {
            get { return gold_; }
            set { gold_ = value; }
        }

        public GDGuildDepositMoneyPacket Clone() { return new GDGuildDepositMoneyPacket(this); }

        public GDGuildDepositMoneyPacket(GDGuildDepositMoneyPacket other) : this()
        {
            guild_id_ = other.guild_id_;
            gold_ = other.gold_;
        }

        public override bool Equals(object other) { return Equals(other as GDGuildDepositMoneyPacket); }
        
        public bool Equals(GDGuildDepositMoneyPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GDGuildDepositMoneyPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
