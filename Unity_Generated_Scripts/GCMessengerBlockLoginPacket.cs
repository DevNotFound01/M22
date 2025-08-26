// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCMessengerBlockLoginPacket : IMessage<GCMessengerBlockLoginPacket>
    {
        private static readonly MessageParser<GCMessengerBlockLoginPacket> _parser = new MessageParser<GCMessengerBlockLoginPacket>(() => new GCMessengerBlockLoginPacket());
        
        public static MessageParser<GCMessengerBlockLoginPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCMessengerBlockLoginPacket() { OnConstruction(); }

        partial void OnConstruction();

        private Google.Protobuf.ByteString name_;
        public Google.Protobuf.ByteString Name
        {
            get { return name_; }
            set { name_ = value; }
        }

        public GCMessengerBlockLoginPacket Clone() { return new GCMessengerBlockLoginPacket(this); }

        public GCMessengerBlockLoginPacket(GCMessengerBlockLoginPacket other) : this()
        {
            name_ = other.name_;
        }

        public override bool Equals(object other) { return Equals(other as GCMessengerBlockLoginPacket); }
        
        public bool Equals(GCMessengerBlockLoginPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCMessengerBlockLoginPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
