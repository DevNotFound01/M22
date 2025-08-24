// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GDGuildAddMemberPacket : IMessage<GDGuildAddMemberPacket>
    {
        private static readonly MessageParser<GDGuildAddMemberPacket> _parser = new MessageParser<GDGuildAddMemberPacket>(() => new GDGuildAddMemberPacket());
        
        public static MessageParser<GDGuildAddMemberPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GDGuildAddMemberPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint pid_;
        public uint Pid
        {
            get { return pid_; }
            set { pid_ = value; }
        }

        private uint guild_id_;
        public uint GuildId
        {
            get { return guild_id_; }
            set { guild_id_ = value; }
        }

        private uint grade_;
        public uint Grade
        {
            get { return grade_; }
            set { grade_ = value; }
        }

        public GDGuildAddMemberPacket Clone() { return new GDGuildAddMemberPacket(this); }

        public GDGuildAddMemberPacket(GDGuildAddMemberPacket other) : this()
        {
            pid_ = other.pid_;
            guild_id_ = other.guild_id_;
            grade_ = other.grade_;
        }

        public override bool Equals(object other) { return Equals(other as GDGuildAddMemberPacket); }
        
        public bool Equals(GDGuildAddMemberPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GDGuildAddMemberPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
