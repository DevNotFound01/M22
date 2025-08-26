// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GDDisconnectPacket : IMessage<GDDisconnectPacket>
    {
        private static readonly MessageParser<GDDisconnectPacket> _parser = new MessageParser<GDDisconnectPacket>(() => new GDDisconnectPacket());
        
        public static MessageParser<GDDisconnectPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GDDisconnectPacket() { OnConstruction(); }

        partial void OnConstruction();

        private Google.Protobuf.ByteString login_;
        public Google.Protobuf.ByteString Login
        {
            get { return login_; }
            set { login_ = value; }
        }

        public GDDisconnectPacket Clone() { return new GDDisconnectPacket(this); }

        public GDDisconnectPacket(GDDisconnectPacket other) : this()
        {
            login_ = other.login_;
        }

        public override bool Equals(object other) { return Equals(other as GDDisconnectPacket); }
        
        public bool Equals(GDDisconnectPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GDDisconnectPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
