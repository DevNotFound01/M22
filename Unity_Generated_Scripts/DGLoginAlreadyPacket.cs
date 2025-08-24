// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class DGLoginAlreadyPacket : IMessage<DGLoginAlreadyPacket>
    {
        private static readonly MessageParser<DGLoginAlreadyPacket> _parser = new MessageParser<DGLoginAlreadyPacket>(() => new DGLoginAlreadyPacket());
        
        public static MessageParser<DGLoginAlreadyPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public DGLoginAlreadyPacket() { OnConstruction(); }

        partial void OnConstruction();

        private Google.Protobuf.ByteString login_;
        public Google.Protobuf.ByteString Login
        {
            get { return login_; }
            set { login_ = value; }
        }

        public DGLoginAlreadyPacket Clone() { return new DGLoginAlreadyPacket(this); }

        public DGLoginAlreadyPacket(DGLoginAlreadyPacket other) : this()
        {
            login_ = other.login_;
        }

        public override bool Equals(object other) { return Equals(other as DGLoginAlreadyPacket); }
        
        public bool Equals(DGLoginAlreadyPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(DGLoginAlreadyPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
