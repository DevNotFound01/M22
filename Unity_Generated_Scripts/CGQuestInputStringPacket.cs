// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGQuestInputStringPacket : IMessage<CGQuestInputStringPacket>
    {
        private static readonly MessageParser<CGQuestInputStringPacket> _parser = new MessageParser<CGQuestInputStringPacket>(() => new CGQuestInputStringPacket());
        
        public static MessageParser<CGQuestInputStringPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGQuestInputStringPacket() { OnConstruction(); }

        partial void OnConstruction();

        private Google.Protobuf.ByteString message_;
        public Google.Protobuf.ByteString Message
        {
            get { return message_; }
            set { message_ = value; }
        }

        public CGQuestInputStringPacket Clone() { return new CGQuestInputStringPacket(this); }

        public CGQuestInputStringPacket(CGQuestInputStringPacket other) : this()
        {
            message_ = other.message_;
        }

        public override bool Equals(object other) { return Equals(other as CGQuestInputStringPacket); }
        
        public bool Equals(CGQuestInputStringPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGQuestInputStringPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
