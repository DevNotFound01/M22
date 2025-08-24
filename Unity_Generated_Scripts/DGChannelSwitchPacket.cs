// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class DGChannelSwitchPacket : IMessage<DGChannelSwitchPacket>
    {
        private static readonly MessageParser<DGChannelSwitchPacket> _parser = new MessageParser<DGChannelSwitchPacket>(() => new DGChannelSwitchPacket());
        
        public static MessageParser<DGChannelSwitchPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public DGChannelSwitchPacket() { OnConstruction(); }

        partial void OnConstruction();

        private Google.Protobuf.ByteString ip_;
        public Google.Protobuf.ByteString Ip
        {
            get { return ip_; }
            set { ip_ = value; }
        }

        private uint port_;
        public uint Port
        {
            get { return port_; }
            set { port_ = value; }
        }

        public DGChannelSwitchPacket Clone() { return new DGChannelSwitchPacket(this); }

        public DGChannelSwitchPacket(DGChannelSwitchPacket other) : this()
        {
            ip_ = other.ip_;
            port_ = other.port_;
        }

        public override bool Equals(object other) { return Equals(other as DGChannelSwitchPacket); }
        
        public bool Equals(DGChannelSwitchPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(DGChannelSwitchPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
