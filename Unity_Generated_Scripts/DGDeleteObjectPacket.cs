// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class DGDeleteObjectPacket : IMessage<DGDeleteObjectPacket>
    {
        private static readonly MessageParser<DGDeleteObjectPacket> _parser = new MessageParser<DGDeleteObjectPacket>(() => new DGDeleteObjectPacket());
        
        public static MessageParser<DGDeleteObjectPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public DGDeleteObjectPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint id_;
        public uint Id
        {
            get { return id_; }
            set { id_ = value; }
        }

        public DGDeleteObjectPacket Clone() { return new DGDeleteObjectPacket(this); }

        public DGDeleteObjectPacket(DGDeleteObjectPacket other) : this()
        {
            id_ = other.id_;
        }

        public override bool Equals(object other) { return Equals(other as DGDeleteObjectPacket); }
        
        public bool Equals(DGDeleteObjectPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(DGDeleteObjectPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
