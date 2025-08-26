// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GDGuildCreatePacket : IMessage<GDGuildCreatePacket>
    {
        private static readonly MessageParser<GDGuildCreatePacket> _parser = new MessageParser<GDGuildCreatePacket>(() => new GDGuildCreatePacket());
        
        public static MessageParser<GDGuildCreatePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GDGuildCreatePacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint guild_id_;
        public uint GuildId
        {
            get { return guild_id_; }
            set { guild_id_ = value; }
        }

        public GDGuildCreatePacket Clone() { return new GDGuildCreatePacket(this); }

        public GDGuildCreatePacket(GDGuildCreatePacket other) : this()
        {
            guild_id_ = other.guild_id_;
        }

        public override bool Equals(object other) { return Equals(other as GDGuildCreatePacket); }
        
        public bool Equals(GDGuildCreatePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GDGuildCreatePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
