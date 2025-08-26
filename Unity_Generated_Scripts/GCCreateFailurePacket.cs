// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCCreateFailurePacket : IMessage<GCCreateFailurePacket>
    {
        private static readonly MessageParser<GCCreateFailurePacket> _parser = new MessageParser<GCCreateFailurePacket>(() => new GCCreateFailurePacket());
        
        public static MessageParser<GCCreateFailurePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCCreateFailurePacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint type_;
        public uint Type
        {
            get { return type_; }
            set { type_ = value; }
        }

        public GCCreateFailurePacket Clone() { return new GCCreateFailurePacket(this); }

        public GCCreateFailurePacket(GCCreateFailurePacket other) : this()
        {
            type_ = other.type_;
        }

        public override bool Equals(object other) { return Equals(other as GCCreateFailurePacket); }
        
        public bool Equals(GCCreateFailurePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCCreateFailurePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
