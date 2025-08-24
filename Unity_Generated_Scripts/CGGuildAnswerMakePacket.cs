// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGGuildAnswerMakePacket : IMessage<CGGuildAnswerMakePacket>
    {
        private static readonly MessageParser<CGGuildAnswerMakePacket> _parser = new MessageParser<CGGuildAnswerMakePacket>(() => new CGGuildAnswerMakePacket());
        
        public static MessageParser<CGGuildAnswerMakePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGGuildAnswerMakePacket() { OnConstruction(); }

        partial void OnConstruction();

        private Google.Protobuf.ByteString guild_name_;
        public Google.Protobuf.ByteString GuildName
        {
            get { return guild_name_; }
            set { guild_name_ = value; }
        }

        public CGGuildAnswerMakePacket Clone() { return new CGGuildAnswerMakePacket(this); }

        public CGGuildAnswerMakePacket(CGGuildAnswerMakePacket other) : this()
        {
            guild_name_ = other.guild_name_;
        }

        public override bool Equals(object other) { return Equals(other as CGGuildAnswerMakePacket); }
        
        public bool Equals(CGGuildAnswerMakePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGGuildAnswerMakePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
