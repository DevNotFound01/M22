// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGChatPacket : IMessage<CGChatPacket>
    {
        private static readonly MessageParser<CGChatPacket> _parser = new MessageParser<CGChatPacket>(() => new CGChatPacket());
        
        public static MessageParser<CGChatPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGChatPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint type_;
        public uint Type
        {
            get { return type_; }
            set { type_ = value; }
        }

        private Google.Protobuf.ByteString message_;
        public Google.Protobuf.ByteString Message
        {
            get { return message_; }
            set { message_ = value; }
        }

        public CGChatPacket Clone() { return new CGChatPacket(this); }

        public CGChatPacket(CGChatPacket other) : this()
        {
            type_ = other.type_;
            message_ = other.message_;
        }

        public override bool Equals(object other) { return Equals(other as CGChatPacket); }
        
        public bool Equals(CGChatPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGChatPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
