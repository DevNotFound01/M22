// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class DGCreateObjectPacket : IMessage<DGCreateObjectPacket>
    {
        private static readonly MessageParser<DGCreateObjectPacket> _parser = new MessageParser<DGCreateObjectPacket>(() => new DGCreateObjectPacket());
        
        public static MessageParser<DGCreateObjectPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public DGCreateObjectPacket() { OnConstruction(); }

        partial void OnConstruction();

        private TBuildingObject object_;
        public TBuildingObject Object
        {
            get { return object_; }
            set { object_ = value; }
        }

        public DGCreateObjectPacket Clone() { return new DGCreateObjectPacket(this); }

        public DGCreateObjectPacket(DGCreateObjectPacket other) : this()
        {
            object_ = other.object_;
        }

        public override bool Equals(object other) { return Equals(other as DGCreateObjectPacket); }
        
        public bool Equals(DGCreateObjectPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(DGCreateObjectPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
