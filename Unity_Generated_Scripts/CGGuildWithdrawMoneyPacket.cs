// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGGuildWithdrawMoneyPacket : IMessage<CGGuildWithdrawMoneyPacket>
    {
        private static readonly MessageParser<CGGuildWithdrawMoneyPacket> _parser = new MessageParser<CGGuildWithdrawMoneyPacket>(() => new CGGuildWithdrawMoneyPacket());
        
        public static MessageParser<CGGuildWithdrawMoneyPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGGuildWithdrawMoneyPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint gold_;
        public uint Gold
        {
            get { return gold_; }
            set { gold_ = value; }
        }

        public CGGuildWithdrawMoneyPacket Clone() { return new CGGuildWithdrawMoneyPacket(this); }

        public CGGuildWithdrawMoneyPacket(CGGuildWithdrawMoneyPacket other) : this()
        {
            gold_ = other.gold_;
        }

        public override bool Equals(object other) { return Equals(other as CGGuildWithdrawMoneyPacket); }
        
        public bool Equals(CGGuildWithdrawMoneyPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGGuildWithdrawMoneyPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
