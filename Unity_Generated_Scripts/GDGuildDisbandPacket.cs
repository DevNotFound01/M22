// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GDGuildDisbandPacket : IMessage<GDGuildDisbandPacket>
    {
        private static readonly MessageParser<GDGuildDisbandPacket> _parser = new MessageParser<GDGuildDisbandPacket>(() => new GDGuildDisbandPacket());
        
        public static MessageParser<GDGuildDisbandPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GDGuildDisbandPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint guild_id_;
        public uint GuildId
        {
            get { return guild_id_; }
            set { guild_id_ = value; }
        }

        public GDGuildDisbandPacket Clone() { return new GDGuildDisbandPacket(this); }

        public GDGuildDisbandPacket(GDGuildDisbandPacket other) : this()
        {
            guild_id_ = other.guild_id_;
        }

        public override bool Equals(object other) { return Equals(other as GDGuildDisbandPacket); }
        
        public bool Equals(GDGuildDisbandPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GDGuildDisbandPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
