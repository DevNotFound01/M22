// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GDSetupPacket : IMessage<GDSetupPacket>
    {
        private static readonly MessageParser<GDSetupPacket> _parser = new MessageParser<GDSetupPacket>(() => new GDSetupPacket());
        
        public static MessageParser<GDSetupPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GDSetupPacket() { OnConstruction(); }

        partial void OnConstruction();

        private Google.Protobuf.ByteString public_ip_;
        public Google.Protobuf.ByteString PublicIp
        {
            get { return public_ip_; }
            set { public_ip_ = value; }
        }

        private uint channel_;
        public uint Channel
        {
            get { return channel_; }
            set { channel_ = value; }
        }

        private uint listen_port_;
        public uint ListenPort
        {
            get { return listen_port_; }
            set { listen_port_ = value; }
        }

        private uint p2p_port_;
        public uint P2pPort
        {
            get { return p2p_port_; }
            set { p2p_port_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<uint> maps_ = new Google.Protobuf.Collections.RepeatedField<uint>();
        public Google.Protobuf.Collections.RepeatedField<uint> Maps { get { return maps_; } }

        private readonly Google.Protobuf.Collections.RepeatedField<TPacketLoginOnSetup> logins_ = new Google.Protobuf.Collections.RepeatedField<TPacketLoginOnSetup>();
        public Google.Protobuf.Collections.RepeatedField<TPacketLoginOnSetup> Logins { get { return logins_; } }

        private bool auth_server_;
        public bool AuthServer
        {
            get { return auth_server_; }
            set { auth_server_ = value; }
        }

        private bool processor_core_;
        public bool ProcessorCore
        {
            get { return processor_core_; }
            set { processor_core_ = value; }
        }

        public GDSetupPacket Clone() { return new GDSetupPacket(this); }

        public GDSetupPacket(GDSetupPacket other) : this()
        {
            public_ip_ = other.public_ip_;
            channel_ = other.channel_;
            listen_port_ = other.listen_port_;
            p2p_port_ = other.p2p_port_;
            maps_.Add(other.maps_);
            logins_.Add(other.logins_);
            auth_server_ = other.auth_server_;
            processor_core_ = other.processor_core_;
        }

        public override bool Equals(object other) { return Equals(other as GDSetupPacket); }
        
        public bool Equals(GDSetupPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GDSetupPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
