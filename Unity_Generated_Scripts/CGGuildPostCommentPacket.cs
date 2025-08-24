// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGGuildPostCommentPacket : IMessage<CGGuildPostCommentPacket>
    {
        private static readonly MessageParser<CGGuildPostCommentPacket> _parser = new MessageParser<CGGuildPostCommentPacket>(() => new CGGuildPostCommentPacket());
        
        public static MessageParser<CGGuildPostCommentPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGGuildPostCommentPacket() { OnConstruction(); }

        partial void OnConstruction();

        private Google.Protobuf.ByteString message_;
        public Google.Protobuf.ByteString Message
        {
            get { return message_; }
            set { message_ = value; }
        }

        public CGGuildPostCommentPacket Clone() { return new CGGuildPostCommentPacket(this); }

        public CGGuildPostCommentPacket(CGGuildPostCommentPacket other) : this()
        {
            message_ = other.message_;
        }

        public override bool Equals(object other) { return Equals(other as CGGuildPostCommentPacket); }
        
        public bool Equals(CGGuildPostCommentPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGGuildPostCommentPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
