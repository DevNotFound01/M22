// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class DGWhitelistIPPacket : IMessage<DGWhitelistIPPacket>
    {
        private static readonly MessageParser<DGWhitelistIPPacket> _parser = new MessageParser<DGWhitelistIPPacket>(() => new DGWhitelistIPPacket());
        
        public static MessageParser<DGWhitelistIPPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public DGWhitelistIPPacket() { OnConstruction(); }

        partial void OnConstruction();

        private string ip_;
        public string Ip
        {
            get { return ip_; }
            set { ip_ = value; }
        }

        public DGWhitelistIPPacket Clone() { return new DGWhitelistIPPacket(this); }

        public DGWhitelistIPPacket(DGWhitelistIPPacket other) : this()
        {
            ip_ = other.ip_;
        }

        public override bool Equals(object other) { return Equals(other as DGWhitelistIPPacket); }
        
        public bool Equals(DGWhitelistIPPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(DGWhitelistIPPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
