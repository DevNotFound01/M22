// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GDGuildSafeboxLoadPacket : IMessage<GDGuildSafeboxLoadPacket>
    {
        private static readonly MessageParser<GDGuildSafeboxLoadPacket> _parser = new MessageParser<GDGuildSafeboxLoadPacket>(() => new GDGuildSafeboxLoadPacket());
        
        public static MessageParser<GDGuildSafeboxLoadPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GDGuildSafeboxLoadPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint guild_id_;
        public uint GuildId
        {
            get { return guild_id_; }
            set { guild_id_ = value; }
        }

        public GDGuildSafeboxLoadPacket Clone() { return new GDGuildSafeboxLoadPacket(this); }

        public GDGuildSafeboxLoadPacket(GDGuildSafeboxLoadPacket other) : this()
        {
            guild_id_ = other.guild_id_;
        }

        public override bool Equals(object other) { return Equals(other as GDGuildSafeboxLoadPacket); }
        
        public bool Equals(GDGuildSafeboxLoadPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GDGuildSafeboxLoadPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
