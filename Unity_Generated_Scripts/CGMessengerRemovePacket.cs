// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGMessengerRemovePacket : IMessage<CGMessengerRemovePacket>
    {
        private static readonly MessageParser<CGMessengerRemovePacket> _parser = new MessageParser<CGMessengerRemovePacket>(() => new CGMessengerRemovePacket());
        
        public static MessageParser<CGMessengerRemovePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGMessengerRemovePacket() { OnConstruction(); }

        partial void OnConstruction();

        private Google.Protobuf.ByteString name_;
        public Google.Protobuf.ByteString Name
        {
            get { return name_; }
            set { name_ = value; }
        }

        public CGMessengerRemovePacket Clone() { return new CGMessengerRemovePacket(this); }

        public CGMessengerRemovePacket(CGMessengerRemovePacket other) : this()
        {
            name_ = other.name_;
        }

        public override bool Equals(object other) { return Equals(other as CGMessengerRemovePacket); }
        
        public bool Equals(CGMessengerRemovePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGMessengerRemovePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
