// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GGDisconnectPacket : IMessage<GGDisconnectPacket>
    {
        private static readonly MessageParser<GGDisconnectPacket> _parser = new MessageParser<GGDisconnectPacket>(() => new GGDisconnectPacket());
        
        public static MessageParser<GGDisconnectPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GGDisconnectPacket() { OnConstruction(); }

        partial void OnConstruction();

        private Google.Protobuf.ByteString login_;
        public Google.Protobuf.ByteString Login
        {
            get { return login_; }
            set { login_ = value; }
        }

        public GGDisconnectPacket Clone() { return new GGDisconnectPacket(this); }

        public GGDisconnectPacket(GGDisconnectPacket other) : this()
        {
            login_ = other.login_;
        }

        public override bool Equals(object other) { return Equals(other as GGDisconnectPacket); }
        
        public bool Equals(GGDisconnectPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GGDisconnectPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
