// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCTargetDeletePacket : IMessage<GCTargetDeletePacket>
    {
        private static readonly MessageParser<GCTargetDeletePacket> _parser = new MessageParser<GCTargetDeletePacket>(() => new GCTargetDeletePacket());
        
        public static MessageParser<GCTargetDeletePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCTargetDeletePacket() { OnConstruction(); }

        partial void OnConstruction();

        private int id_;
        public int Id
        {
            get { return id_; }
            set { id_ = value; }
        }

        public GCTargetDeletePacket Clone() { return new GCTargetDeletePacket(this); }

        public GCTargetDeletePacket(GCTargetDeletePacket other) : this()
        {
            id_ = other.id_;
        }

        public override bool Equals(object other) { return Equals(other as GCTargetDeletePacket); }
        
        public bool Equals(GCTargetDeletePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCTargetDeletePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
