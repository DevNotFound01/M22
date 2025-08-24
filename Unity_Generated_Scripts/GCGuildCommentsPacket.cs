// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCGuildCommentsPacket : IMessage<GCGuildCommentsPacket>
    {
        private static readonly MessageParser<GCGuildCommentsPacket> _parser = new MessageParser<GCGuildCommentsPacket>(() => new GCGuildCommentsPacket());
        
        public static MessageParser<GCGuildCommentsPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCGuildCommentsPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint id_;
        public uint Id
        {
            get { return id_; }
            set { id_ = value; }
        }

        private Google.Protobuf.ByteString name_;
        public Google.Protobuf.ByteString Name
        {
            get { return name_; }
            set { name_ = value; }
        }

        private Google.Protobuf.ByteString message_;
        public Google.Protobuf.ByteString Message
        {
            get { return message_; }
            set { message_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<Comment> comments_ = new Google.Protobuf.Collections.RepeatedField<Comment>();
        public Google.Protobuf.Collections.RepeatedField<Comment> Comments { get { return comments_; } }

        public GCGuildCommentsPacket Clone() { return new GCGuildCommentsPacket(this); }

        public GCGuildCommentsPacket(GCGuildCommentsPacket other) : this()
        {
            id_ = other.id_;
            name_ = other.name_;
            message_ = other.message_;
            comments_.Add(other.comments_);
        }

        public override bool Equals(object other) { return Equals(other as GCGuildCommentsPacket); }
        
        public bool Equals(GCGuildCommentsPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCGuildCommentsPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
