// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GDGuildChangeLadderPointPacket : IMessage<GDGuildChangeLadderPointPacket>
    {
        private static readonly MessageParser<GDGuildChangeLadderPointPacket> _parser = new MessageParser<GDGuildChangeLadderPointPacket>(() => new GDGuildChangeLadderPointPacket());
        
        public static MessageParser<GDGuildChangeLadderPointPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GDGuildChangeLadderPointPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint guild_id_;
        public uint GuildId
        {
            get { return guild_id_; }
            set { guild_id_ = value; }
        }

        private int change_;
        public int Change
        {
            get { return change_; }
            set { change_ = value; }
        }

        public GDGuildChangeLadderPointPacket Clone() { return new GDGuildChangeLadderPointPacket(this); }

        public GDGuildChangeLadderPointPacket(GDGuildChangeLadderPointPacket other) : this()
        {
            guild_id_ = other.guild_id_;
            change_ = other.change_;
        }

        public override bool Equals(object other) { return Equals(other as GDGuildChangeLadderPointPacket); }
        
        public bool Equals(GDGuildChangeLadderPointPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GDGuildChangeLadderPointPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
