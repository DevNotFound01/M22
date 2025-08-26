// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GGLoginPingPacket : IMessage<GGLoginPingPacket>
    {
        private static readonly MessageParser<GGLoginPingPacket> _parser = new MessageParser<GGLoginPingPacket>(() => new GGLoginPingPacket());
        
        public static MessageParser<GGLoginPingPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GGLoginPingPacket() { OnConstruction(); }

        partial void OnConstruction();

        private Google.Protobuf.ByteString login_;
        public Google.Protobuf.ByteString Login
        {
            get { return login_; }
            set { login_ = value; }
        }

        public GGLoginPingPacket Clone() { return new GGLoginPingPacket(this); }

        public GGLoginPingPacket(GGLoginPingPacket other) : this()
        {
            login_ = other.login_;
        }

        public override bool Equals(object other) { return Equals(other as GGLoginPingPacket); }
        
        public bool Equals(GGLoginPingPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GGLoginPingPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
