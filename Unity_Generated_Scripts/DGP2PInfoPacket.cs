// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class DGP2PInfoPacket : IMessage<DGP2PInfoPacket>
    {
        private static readonly MessageParser<DGP2PInfoPacket> _parser = new MessageParser<DGP2PInfoPacket>(() => new DGP2PInfoPacket());
        
        public static MessageParser<DGP2PInfoPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public DGP2PInfoPacket() { OnConstruction(); }

        partial void OnConstruction();

        private Google.Protobuf.ByteString host_;
        public Google.Protobuf.ByteString Host
        {
            get { return host_; }
            set { host_ = value; }
        }

        private uint port_;
        public uint Port
        {
            get { return port_; }
            set { port_ = value; }
        }

        private uint listen_port_;
        public uint ListenPort
        {
            get { return listen_port_; }
            set { listen_port_ = value; }
        }

        private uint channel_;
        public uint Channel
        {
            get { return channel_; }
            set { channel_ = value; }
        }

        private bool processor_core_;
        public bool ProcessorCore
        {
            get { return processor_core_; }
            set { processor_core_ = value; }
        }

        public DGP2PInfoPacket Clone() { return new DGP2PInfoPacket(this); }

        public DGP2PInfoPacket(DGP2PInfoPacket other) : this()
        {
            host_ = other.host_;
            port_ = other.port_;
            listen_port_ = other.listen_port_;
            channel_ = other.channel_;
            processor_core_ = other.processor_core_;
        }

        public override bool Equals(object other) { return Equals(other as DGP2PInfoPacket); }
        
        public bool Equals(DGP2PInfoPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(DGP2PInfoPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
