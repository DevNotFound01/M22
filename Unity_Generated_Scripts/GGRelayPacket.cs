// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GGRelayPacket : IMessage<GGRelayPacket>
    {
        private static readonly MessageParser<GGRelayPacket> _parser = new MessageParser<GGRelayPacket>(() => new GGRelayPacket());
        
        public static MessageParser<GGRelayPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GGRelayPacket() { OnConstruction(); }

        partial void OnConstruction();

        private Google.Protobuf.ByteString name_;
        public Google.Protobuf.ByteString Name
        {
            get { return name_; }
            set { name_ = value; }
        }

        private uint pid_;
        public uint Pid
        {
            get { return pid_; }
            set { pid_ = value; }
        }

        private uint relay_header_;
        public uint RelayHeader
        {
            get { return relay_header_; }
            set { relay_header_ = value; }
        }

        private Google.Protobuf.ByteString relay_;
        public Google.Protobuf.ByteString Relay
        {
            get { return relay_; }
            set { relay_ = value; }
        }

        public GGRelayPacket Clone() { return new GGRelayPacket(this); }

        public GGRelayPacket(GGRelayPacket other) : this()
        {
            name_ = other.name_;
            pid_ = other.pid_;
            relay_header_ = other.relay_header_;
            relay_ = other.relay_;
        }

        public override bool Equals(object other) { return Equals(other as GGRelayPacket); }
        
        public bool Equals(GGRelayPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GGRelayPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
