// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GDForceItemDeletePacket : IMessage<GDForceItemDeletePacket>
    {
        private static readonly MessageParser<GDForceItemDeletePacket> _parser = new MessageParser<GDForceItemDeletePacket>(() => new GDForceItemDeletePacket());
        
        public static MessageParser<GDForceItemDeletePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GDForceItemDeletePacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint id_;
        public uint Id
        {
            get { return id_; }
            set { id_ = value; }
        }

        public GDForceItemDeletePacket Clone() { return new GDForceItemDeletePacket(this); }

        public GDForceItemDeletePacket(GDForceItemDeletePacket other) : this()
        {
            id_ = other.id_;
        }

        public override bool Equals(object other) { return Equals(other as GDForceItemDeletePacket); }
        
        public bool Equals(GDForceItemDeletePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GDForceItemDeletePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
