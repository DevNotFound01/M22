// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GGSetupPacket : IMessage<GGSetupPacket>
    {
        private static readonly MessageParser<GGSetupPacket> _parser = new MessageParser<GGSetupPacket>(() => new GGSetupPacket());
        
        public static MessageParser<GGSetupPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GGSetupPacket() { OnConstruction(); }

        partial void OnConstruction();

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

        public GGSetupPacket Clone() { return new GGSetupPacket(this); }

        public GGSetupPacket(GGSetupPacket other) : this()
        {
            port_ = other.port_;
            listen_port_ = other.listen_port_;
            channel_ = other.channel_;
            processor_core_ = other.processor_core_;
        }

        public override bool Equals(object other) { return Equals(other as GGSetupPacket); }
        
        public bool Equals(GGSetupPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GGSetupPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
