// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GGPlayerPacket : IMessage<GGPlayerPacket>
    {
        private static readonly MessageParser<GGPlayerPacket> _parser = new MessageParser<GGPlayerPacket>(() => new GGPlayerPacket());
        
        public static MessageParser<GGPlayerPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GGPlayerPacket() { OnConstruction(); }

        partial void OnConstruction();

        private int language_;
        public int Language
        {
            get { return language_; }
            set { language_ = value; }
        }

        private uint empire_;
        public uint Empire
        {
            get { return empire_; }
            set { empire_ = value; }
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

        public GGPlayerPacket Clone() { return new GGPlayerPacket(this); }

        public GGPlayerPacket(GGPlayerPacket other) : this()
        {
            language_ = other.language_;
            empire_ = other.empire_;
            pid_ = other.pid_;
            relay_header_ = other.relay_header_;
            relay_ = other.relay_;
        }

        public override bool Equals(object other) { return Equals(other as GGPlayerPacket); }
        
        public bool Equals(GGPlayerPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GGPlayerPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
