// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCDragonSoulRefinePacket : IMessage<GCDragonSoulRefinePacket>
    {
        private static readonly MessageParser<GCDragonSoulRefinePacket> _parser = new MessageParser<GCDragonSoulRefinePacket>(() => new GCDragonSoulRefinePacket());
        
        public static MessageParser<GCDragonSoulRefinePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCDragonSoulRefinePacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint sub_type_;
        public uint SubType
        {
            get { return sub_type_; }
            set { sub_type_ = value; }
        }

        private TItemPos cell_;
        public TItemPos Cell
        {
            get { return cell_; }
            set { cell_ = value; }
        }

        public GCDragonSoulRefinePacket Clone() { return new GCDragonSoulRefinePacket(this); }

        public GCDragonSoulRefinePacket(GCDragonSoulRefinePacket other) : this()
        {
            sub_type_ = other.sub_type_;
            cell_ = other.cell_;
        }

        public override bool Equals(object other) { return Equals(other as GCDragonSoulRefinePacket); }
        
        public bool Equals(GCDragonSoulRefinePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCDragonSoulRefinePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
