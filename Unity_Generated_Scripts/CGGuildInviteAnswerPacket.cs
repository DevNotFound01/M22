// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGGuildInviteAnswerPacket : IMessage<CGGuildInviteAnswerPacket>
    {
        private static readonly MessageParser<CGGuildInviteAnswerPacket> _parser = new MessageParser<CGGuildInviteAnswerPacket>(() => new CGGuildInviteAnswerPacket());
        
        public static MessageParser<CGGuildInviteAnswerPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGGuildInviteAnswerPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint guild_id_;
        public uint GuildId
        {
            get { return guild_id_; }
            set { guild_id_ = value; }
        }

        private bool accept_;
        public bool Accept
        {
            get { return accept_; }
            set { accept_ = value; }
        }

        public CGGuildInviteAnswerPacket Clone() { return new CGGuildInviteAnswerPacket(this); }

        public CGGuildInviteAnswerPacket(CGGuildInviteAnswerPacket other) : this()
        {
            guild_id_ = other.guild_id_;
            accept_ = other.accept_;
        }

        public override bool Equals(object other) { return Equals(other as CGGuildInviteAnswerPacket); }
        
        public bool Equals(CGGuildInviteAnswerPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGGuildInviteAnswerPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
