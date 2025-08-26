// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GDGuildSafeboxGetGoldPacket : IMessage<GDGuildSafeboxGetGoldPacket>
    {
        private static readonly MessageParser<GDGuildSafeboxGetGoldPacket> _parser = new MessageParser<GDGuildSafeboxGetGoldPacket>(() => new GDGuildSafeboxGetGoldPacket());
        
        public static MessageParser<GDGuildSafeboxGetGoldPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GDGuildSafeboxGetGoldPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint pid_;
        public uint Pid
        {
            get { return pid_; }
            set { pid_ = value; }
        }

        private Google.Protobuf.ByteString name_;
        public Google.Protobuf.ByteString Name
        {
            get { return name_; }
            set { name_ = value; }
        }

        private uint guild_id_;
        public uint GuildId
        {
            get { return guild_id_; }
            set { guild_id_ = value; }
        }

        private ulong gold_;
        public ulong Gold
        {
            get { return gold_; }
            set { gold_ = value; }
        }

        public GDGuildSafeboxGetGoldPacket Clone() { return new GDGuildSafeboxGetGoldPacket(this); }

        public GDGuildSafeboxGetGoldPacket(GDGuildSafeboxGetGoldPacket other) : this()
        {
            pid_ = other.pid_;
            name_ = other.name_;
            guild_id_ = other.guild_id_;
            gold_ = other.gold_;
        }

        public override bool Equals(object other) { return Equals(other as GDGuildSafeboxGetGoldPacket); }
        
        public bool Equals(GDGuildSafeboxGetGoldPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GDGuildSafeboxGetGoldPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
