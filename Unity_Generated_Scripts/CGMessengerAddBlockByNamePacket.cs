// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGMessengerAddBlockByNamePacket : IMessage<CGMessengerAddBlockByNamePacket>
    {
        private static readonly MessageParser<CGMessengerAddBlockByNamePacket> _parser = new MessageParser<CGMessengerAddBlockByNamePacket>(() => new CGMessengerAddBlockByNamePacket());
        
        public static MessageParser<CGMessengerAddBlockByNamePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGMessengerAddBlockByNamePacket() { OnConstruction(); }

        partial void OnConstruction();

        private Google.Protobuf.ByteString name_;
        public Google.Protobuf.ByteString Name
        {
            get { return name_; }
            set { name_ = value; }
        }

        public CGMessengerAddBlockByNamePacket Clone() { return new CGMessengerAddBlockByNamePacket(this); }

        public CGMessengerAddBlockByNamePacket(CGMessengerAddBlockByNamePacket other) : this()
        {
            name_ = other.name_;
        }

        public override bool Equals(object other) { return Equals(other as CGMessengerAddBlockByNamePacket); }
        
        public bool Equals(CGMessengerAddBlockByNamePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGMessengerAddBlockByNamePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
