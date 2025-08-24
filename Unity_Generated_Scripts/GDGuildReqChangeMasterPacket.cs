// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GDGuildReqChangeMasterPacket : IMessage<GDGuildReqChangeMasterPacket>
    {
        private static readonly MessageParser<GDGuildReqChangeMasterPacket> _parser = new MessageParser<GDGuildReqChangeMasterPacket>(() => new GDGuildReqChangeMasterPacket());
        
        public static MessageParser<GDGuildReqChangeMasterPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GDGuildReqChangeMasterPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint guild_id_;
        public uint GuildId
        {
            get { return guild_id_; }
            set { guild_id_ = value; }
        }

        private uint id_from_;
        public uint IdFrom
        {
            get { return id_from_; }
            set { id_from_ = value; }
        }

        private uint id_to_;
        public uint IdTo
        {
            get { return id_to_; }
            set { id_to_ = value; }
        }

        public GDGuildReqChangeMasterPacket Clone() { return new GDGuildReqChangeMasterPacket(this); }

        public GDGuildReqChangeMasterPacket(GDGuildReqChangeMasterPacket other) : this()
        {
            guild_id_ = other.guild_id_;
            id_from_ = other.id_from_;
            id_to_ = other.id_to_;
        }

        public override bool Equals(object other) { return Equals(other as GDGuildReqChangeMasterPacket); }
        
        public bool Equals(GDGuildReqChangeMasterPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GDGuildReqChangeMasterPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
