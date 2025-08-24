// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GGGuildChatPacket : IMessage<GGGuildChatPacket>
    {
        private static readonly MessageParser<GGGuildChatPacket> _parser = new MessageParser<GGGuildChatPacket>(() => new GGGuildChatPacket());
        
        public static MessageParser<GGGuildChatPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GGGuildChatPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint guild_id_;
        public uint GuildId
        {
            get { return guild_id_; }
            set { guild_id_ = value; }
        }

        private Google.Protobuf.ByteString message_;
        public Google.Protobuf.ByteString Message
        {
            get { return message_; }
            set { message_ = value; }
        }

        public GGGuildChatPacket Clone() { return new GGGuildChatPacket(this); }

        public GGGuildChatPacket(GGGuildChatPacket other) : this()
        {
            guild_id_ = other.guild_id_;
            message_ = other.message_;
        }

        public override bool Equals(object other) { return Equals(other as GGGuildChatPacket); }
        
        public bool Equals(GGGuildChatPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GGGuildChatPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
