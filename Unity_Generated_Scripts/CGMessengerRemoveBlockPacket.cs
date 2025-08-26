// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGMessengerRemoveBlockPacket : IMessage<CGMessengerRemoveBlockPacket>
    {
        private static readonly MessageParser<CGMessengerRemoveBlockPacket> _parser = new MessageParser<CGMessengerRemoveBlockPacket>(() => new CGMessengerRemoveBlockPacket());
        
        public static MessageParser<CGMessengerRemoveBlockPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGMessengerRemoveBlockPacket() { OnConstruction(); }

        partial void OnConstruction();

        private Google.Protobuf.ByteString name_;
        public Google.Protobuf.ByteString Name
        {
            get { return name_; }
            set { name_ = value; }
        }

        public CGMessengerRemoveBlockPacket Clone() { return new CGMessengerRemoveBlockPacket(this); }

        public CGMessengerRemoveBlockPacket(CGMessengerRemoveBlockPacket other) : this()
        {
            name_ = other.name_;
        }

        public override bool Equals(object other) { return Equals(other as CGMessengerRemoveBlockPacket); }
        
        public bool Equals(CGMessengerRemoveBlockPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGMessengerRemoveBlockPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
