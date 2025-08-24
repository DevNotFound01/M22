// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GDGuildChangeMemberDataPacket : IMessage<GDGuildChangeMemberDataPacket>
    {
        private static readonly MessageParser<GDGuildChangeMemberDataPacket> _parser = new MessageParser<GDGuildChangeMemberDataPacket>(() => new GDGuildChangeMemberDataPacket());
        
        public static MessageParser<GDGuildChangeMemberDataPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GDGuildChangeMemberDataPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint guild_id_;
        public uint GuildId
        {
            get { return guild_id_; }
            set { guild_id_ = value; }
        }

        private uint pid_;
        public uint Pid
        {
            get { return pid_; }
            set { pid_ = value; }
        }

        private uint offer_;
        public uint Offer
        {
            get { return offer_; }
            set { offer_ = value; }
        }

        private uint level_;
        public uint Level
        {
            get { return level_; }
            set { level_ = value; }
        }

        private uint grade_;
        public uint Grade
        {
            get { return grade_; }
            set { grade_ = value; }
        }

        public GDGuildChangeMemberDataPacket Clone() { return new GDGuildChangeMemberDataPacket(this); }

        public GDGuildChangeMemberDataPacket(GDGuildChangeMemberDataPacket other) : this()
        {
            guild_id_ = other.guild_id_;
            pid_ = other.pid_;
            offer_ = other.offer_;
            level_ = other.level_;
            grade_ = other.grade_;
        }

        public override bool Equals(object other) { return Equals(other as GDGuildChangeMemberDataPacket); }
        
        public bool Equals(GDGuildChangeMemberDataPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GDGuildChangeMemberDataPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
