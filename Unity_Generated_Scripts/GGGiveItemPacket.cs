// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GGGiveItemPacket : IMessage<GGGiveItemPacket>
    {
        private static readonly MessageParser<GGGiveItemPacket> _parser = new MessageParser<GGGiveItemPacket>(() => new GGGiveItemPacket());
        
        public static MessageParser<GGGiveItemPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GGGiveItemPacket() { OnConstruction(); }

        partial void OnConstruction();

        private TItemData item_;
        public TItemData Item
        {
            get { return item_; }
            set { item_ = value; }
        }

        private bool no_refund_;
        public bool NoRefund
        {
            get { return no_refund_; }
            set { no_refund_ = value; }
        }

        public GGGiveItemPacket Clone() { return new GGGiveItemPacket(this); }

        public GGGiveItemPacket(GGGiveItemPacket other) : this()
        {
            item_ = other.item_;
            no_refund_ = other.no_refund_;
        }

        public override bool Equals(object other) { return Equals(other as GGGiveItemPacket); }
        
        public bool Equals(GGGiveItemPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GGGiveItemPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
