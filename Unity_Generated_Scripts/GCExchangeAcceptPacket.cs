// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCExchangeAcceptPacket : IMessage<GCExchangeAcceptPacket>
    {
        private static readonly MessageParser<GCExchangeAcceptPacket> _parser = new MessageParser<GCExchangeAcceptPacket>(() => new GCExchangeAcceptPacket());
        
        public static MessageParser<GCExchangeAcceptPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCExchangeAcceptPacket() { OnConstruction(); }

        partial void OnConstruction();

        private bool accept_;
        public bool Accept
        {
            get { return accept_; }
            set { accept_ = value; }
        }

        private bool is_me_;
        public bool IsMe
        {
            get { return is_me_; }
            set { is_me_ = value; }
        }

        public GCExchangeAcceptPacket Clone() { return new GCExchangeAcceptPacket(this); }

        public GCExchangeAcceptPacket(GCExchangeAcceptPacket other) : this()
        {
            accept_ = other.accept_;
            is_me_ = other.is_me_;
        }

        public override bool Equals(object other) { return Equals(other as GCExchangeAcceptPacket); }
        
        public bool Equals(GCExchangeAcceptPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCExchangeAcceptPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
