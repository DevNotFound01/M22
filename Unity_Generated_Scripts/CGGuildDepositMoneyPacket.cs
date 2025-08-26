// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGGuildDepositMoneyPacket : IMessage<CGGuildDepositMoneyPacket>
    {
        private static readonly MessageParser<CGGuildDepositMoneyPacket> _parser = new MessageParser<CGGuildDepositMoneyPacket>(() => new CGGuildDepositMoneyPacket());
        
        public static MessageParser<CGGuildDepositMoneyPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGGuildDepositMoneyPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint gold_;
        public uint Gold
        {
            get { return gold_; }
            set { gold_ = value; }
        }

        public CGGuildDepositMoneyPacket Clone() { return new CGGuildDepositMoneyPacket(this); }

        public CGGuildDepositMoneyPacket(CGGuildDepositMoneyPacket other) : this()
        {
            gold_ = other.gold_;
        }

        public override bool Equals(object other) { return Equals(other as CGGuildDepositMoneyPacket); }
        
        public bool Equals(CGGuildDepositMoneyPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGGuildDepositMoneyPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
