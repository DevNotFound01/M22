// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GGGuildChangeNamePacket : IMessage<GGGuildChangeNamePacket>
    {
        private static readonly MessageParser<GGGuildChangeNamePacket> _parser = new MessageParser<GGGuildChangeNamePacket>(() => new GGGuildChangeNamePacket());
        
        public static MessageParser<GGGuildChangeNamePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GGGuildChangeNamePacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint guild_id_;
        public uint GuildId
        {
            get { return guild_id_; }
            set { guild_id_ = value; }
        }

        private Google.Protobuf.ByteString name_;
        public Google.Protobuf.ByteString Name
        {
            get { return name_; }
            set { name_ = value; }
        }

        public GGGuildChangeNamePacket Clone() { return new GGGuildChangeNamePacket(this); }

        public GGGuildChangeNamePacket(GGGuildChangeNamePacket other) : this()
        {
            guild_id_ = other.guild_id_;
            name_ = other.name_;
        }

        public override bool Equals(object other) { return Equals(other as GGGuildChangeNamePacket); }
        
        public bool Equals(GGGuildChangeNamePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GGGuildChangeNamePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
