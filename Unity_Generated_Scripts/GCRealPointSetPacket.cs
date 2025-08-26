// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCRealPointSetPacket : IMessage<GCRealPointSetPacket>
    {
        private static readonly MessageParser<GCRealPointSetPacket> _parser = new MessageParser<GCRealPointSetPacket>(() => new GCRealPointSetPacket());
        
        public static MessageParser<GCRealPointSetPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCRealPointSetPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint type_;
        public uint Type
        {
            get { return type_; }
            set { type_ = value; }
        }

        private long value_;
        public long Value
        {
            get { return value_; }
            set { value_ = value; }
        }

        public GCRealPointSetPacket Clone() { return new GCRealPointSetPacket(this); }

        public GCRealPointSetPacket(GCRealPointSetPacket other) : this()
        {
            type_ = other.type_;
            value_ = other.value_;
        }

        public override bool Equals(object other) { return Equals(other as GCRealPointSetPacket); }
        
        public bool Equals(GCRealPointSetPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCRealPointSetPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
