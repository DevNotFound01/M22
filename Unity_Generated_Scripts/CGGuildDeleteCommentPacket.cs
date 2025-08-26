// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGGuildDeleteCommentPacket : IMessage<CGGuildDeleteCommentPacket>
    {
        private static readonly MessageParser<CGGuildDeleteCommentPacket> _parser = new MessageParser<CGGuildDeleteCommentPacket>(() => new CGGuildDeleteCommentPacket());
        
        public static MessageParser<CGGuildDeleteCommentPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGGuildDeleteCommentPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint comment_id_;
        public uint CommentId
        {
            get { return comment_id_; }
            set { comment_id_ = value; }
        }

        public CGGuildDeleteCommentPacket Clone() { return new CGGuildDeleteCommentPacket(this); }

        public CGGuildDeleteCommentPacket(CGGuildDeleteCommentPacket other) : this()
        {
            comment_id_ = other.comment_id_;
        }

        public override bool Equals(object other) { return Equals(other as CGGuildDeleteCommentPacket); }
        
        public bool Equals(CGGuildDeleteCommentPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGGuildDeleteCommentPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
