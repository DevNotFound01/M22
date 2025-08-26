// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GDDeleteObjectPacket : IMessage<GDDeleteObjectPacket>
    {
        private static readonly MessageParser<GDDeleteObjectPacket> _parser = new MessageParser<GDDeleteObjectPacket>(() => new GDDeleteObjectPacket());
        
        public static MessageParser<GDDeleteObjectPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GDDeleteObjectPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint id_;
        public uint Id
        {
            get { return id_; }
            set { id_ = value; }
        }

        public GDDeleteObjectPacket Clone() { return new GDDeleteObjectPacket(this); }

        public GDDeleteObjectPacket(GDDeleteObjectPacket other) : this()
        {
            id_ = other.id_;
        }

        public override bool Equals(object other) { return Equals(other as GDDeleteObjectPacket); }
        
        public bool Equals(GDDeleteObjectPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GDDeleteObjectPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
