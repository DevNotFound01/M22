// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GDGuildSafeboxMovePacket : IMessage<GDGuildSafeboxMovePacket>
    {
        private static readonly MessageParser<GDGuildSafeboxMovePacket> _parser = new MessageParser<GDGuildSafeboxMovePacket>(() => new GDGuildSafeboxMovePacket());
        
        public static MessageParser<GDGuildSafeboxMovePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GDGuildSafeboxMovePacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint guild_id_;
        public uint GuildId
        {
            get { return guild_id_; }
            set { guild_id_ = value; }
        }

        private uint source_slot_;
        public uint SourceSlot
        {
            get { return source_slot_; }
            set { source_slot_ = value; }
        }

        private uint target_slot_;
        public uint TargetSlot
        {
            get { return target_slot_; }
            set { target_slot_ = value; }
        }

        public GDGuildSafeboxMovePacket Clone() { return new GDGuildSafeboxMovePacket(this); }

        public GDGuildSafeboxMovePacket(GDGuildSafeboxMovePacket other) : this()
        {
            guild_id_ = other.guild_id_;
            source_slot_ = other.source_slot_;
            target_slot_ = other.target_slot_;
        }

        public override bool Equals(object other) { return Equals(other as GDGuildSafeboxMovePacket); }
        
        public bool Equals(GDGuildSafeboxMovePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GDGuildSafeboxMovePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
