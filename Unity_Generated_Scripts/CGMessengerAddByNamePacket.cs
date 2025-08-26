// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGMessengerAddByNamePacket : IMessage<CGMessengerAddByNamePacket>
    {
        private static readonly MessageParser<CGMessengerAddByNamePacket> _parser = new MessageParser<CGMessengerAddByNamePacket>(() => new CGMessengerAddByNamePacket());
        
        public static MessageParser<CGMessengerAddByNamePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGMessengerAddByNamePacket() { OnConstruction(); }

        partial void OnConstruction();

        private Google.Protobuf.ByteString name_;
        public Google.Protobuf.ByteString Name
        {
            get { return name_; }
            set { name_ = value; }
        }

        public CGMessengerAddByNamePacket Clone() { return new CGMessengerAddByNamePacket(this); }

        public CGMessengerAddByNamePacket(CGMessengerAddByNamePacket other) : this()
        {
            name_ = other.name_;
        }

        public override bool Equals(object other) { return Equals(other as CGMessengerAddByNamePacket); }
        
        public bool Equals(CGMessengerAddByNamePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGMessengerAddByNamePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
