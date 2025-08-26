// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGDragonSoulRefinePacket : IMessage<CGDragonSoulRefinePacket>
    {
        private static readonly MessageParser<CGDragonSoulRefinePacket> _parser = new MessageParser<CGDragonSoulRefinePacket>(() => new CGDragonSoulRefinePacket());
        
        public static MessageParser<CGDragonSoulRefinePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGDragonSoulRefinePacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint sub_type_;
        public uint SubType
        {
            get { return sub_type_; }
            set { sub_type_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<TItemPos> item_grid_ = new Google.Protobuf.Collections.RepeatedField<TItemPos>();
        public Google.Protobuf.Collections.RepeatedField<TItemPos> ItemGrid { get { return item_grid_; } }

        public CGDragonSoulRefinePacket Clone() { return new CGDragonSoulRefinePacket(this); }

        public CGDragonSoulRefinePacket(CGDragonSoulRefinePacket other) : this()
        {
            sub_type_ = other.sub_type_;
            item_grid_.Add(other.item_grid_);
        }

        public override bool Equals(object other) { return Equals(other as CGDragonSoulRefinePacket); }
        
        public bool Equals(CGDragonSoulRefinePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGDragonSoulRefinePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
