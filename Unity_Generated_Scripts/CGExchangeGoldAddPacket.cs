// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGExchangeGoldAddPacket : IMessage<CGExchangeGoldAddPacket>
    {
        private static readonly MessageParser<CGExchangeGoldAddPacket> _parser = new MessageParser<CGExchangeGoldAddPacket>(() => new CGExchangeGoldAddPacket());
        
        public static MessageParser<CGExchangeGoldAddPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGExchangeGoldAddPacket() { OnConstruction(); }

        partial void OnConstruction();

        private ulong gold_;
        public ulong Gold
        {
            get { return gold_; }
            set { gold_ = value; }
        }

        public CGExchangeGoldAddPacket Clone() { return new CGExchangeGoldAddPacket(this); }

        public CGExchangeGoldAddPacket(CGExchangeGoldAddPacket other) : this()
        {
            gold_ = other.gold_;
        }

        public override bool Equals(object other) { return Equals(other as CGExchangeGoldAddPacket); }
        
        public bool Equals(CGExchangeGoldAddPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGExchangeGoldAddPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
