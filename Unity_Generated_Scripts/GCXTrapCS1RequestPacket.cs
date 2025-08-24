// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCXTrapCS1RequestPacket : IMessage<GCXTrapCS1RequestPacket>
    {
        private static readonly MessageParser<GCXTrapCS1RequestPacket> _parser = new MessageParser<GCXTrapCS1RequestPacket>(() => new GCXTrapCS1RequestPacket());
        
        public static MessageParser<GCXTrapCS1RequestPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCXTrapCS1RequestPacket() { OnConstruction(); }

        partial void OnConstruction();

        private Google.Protobuf.ByteString data_;
        public Google.Protobuf.ByteString Data
        {
            get { return data_; }
            set { data_ = value; }
        }

        public GCXTrapCS1RequestPacket Clone() { return new GCXTrapCS1RequestPacket(this); }

        public GCXTrapCS1RequestPacket(GCXTrapCS1RequestPacket other) : this()
        {
            data_ = other.data_;
        }

        public override bool Equals(object other) { return Equals(other as GCXTrapCS1RequestPacket); }
        
        public bool Equals(GCXTrapCS1RequestPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCXTrapCS1RequestPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
