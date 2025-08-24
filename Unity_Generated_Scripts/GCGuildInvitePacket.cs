// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCGuildInvitePacket : IMessage<GCGuildInvitePacket>
    {
        private static readonly MessageParser<GCGuildInvitePacket> _parser = new MessageParser<GCGuildInvitePacket>(() => new GCGuildInvitePacket());
        
        public static MessageParser<GCGuildInvitePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCGuildInvitePacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint guild_id_;
        public uint GuildId
        {
            get { return guild_id_; }
            set { guild_id_ = value; }
        }

        private Google.Protobuf.ByteString guild_name_;
        public Google.Protobuf.ByteString GuildName
        {
            get { return guild_name_; }
            set { guild_name_ = value; }
        }

        public GCGuildInvitePacket Clone() { return new GCGuildInvitePacket(this); }

        public GCGuildInvitePacket(GCGuildInvitePacket other) : this()
        {
            guild_id_ = other.guild_id_;
            guild_name_ = other.guild_name_;
        }

        public override bool Equals(object other) { return Equals(other as GCGuildInvitePacket); }
        
        public bool Equals(GCGuildInvitePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCGuildInvitePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
