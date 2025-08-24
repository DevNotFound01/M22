// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCExchangeGoldAddPacket : IMessage<GCExchangeGoldAddPacket>
    {
        private static readonly MessageParser<GCExchangeGoldAddPacket> _parser = new MessageParser<GCExchangeGoldAddPacket>(() => new GCExchangeGoldAddPacket());
        
        public static MessageParser<GCExchangeGoldAddPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCExchangeGoldAddPacket() { OnConstruction(); }

        partial void OnConstruction();

        private long gold_;
        public long Gold
        {
            get { return gold_; }
            set { gold_ = value; }
        }

        private bool is_me_;
        public bool IsMe
        {
            get { return is_me_; }
            set { is_me_ = value; }
        }

        public GCExchangeGoldAddPacket Clone() { return new GCExchangeGoldAddPacket(this); }

        public GCExchangeGoldAddPacket(GCExchangeGoldAddPacket other) : this()
        {
            gold_ = other.gold_;
            is_me_ = other.is_me_;
        }

        public override bool Equals(object other) { return Equals(other as GCExchangeGoldAddPacket); }
        
        public bool Equals(GCExchangeGoldAddPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCExchangeGoldAddPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
