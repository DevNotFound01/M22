// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class DGGuildAddMemberPacket : IMessage<DGGuildAddMemberPacket>
    {
        private static readonly MessageParser<DGGuildAddMemberPacket> _parser = new MessageParser<DGGuildAddMemberPacket>(() => new DGGuildAddMemberPacket());
        
        public static MessageParser<DGGuildAddMemberPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public DGGuildAddMemberPacket() { OnConstruction(); }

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

        private uint grade_;
        public uint Grade
        {
            get { return grade_; }
            set { grade_ = value; }
        }

        private bool is_general_;
        public bool IsGeneral
        {
            get { return is_general_; }
            set { is_general_ = value; }
        }

        private uint job_;
        public uint Job
        {
            get { return job_; }
            set { job_ = value; }
        }

        private uint level_;
        public uint Level
        {
            get { return level_; }
            set { level_ = value; }
        }

        private uint offer_;
        public uint Offer
        {
            get { return offer_; }
            set { offer_ = value; }
        }

        private Google.Protobuf.ByteString name_;
        public Google.Protobuf.ByteString Name
        {
            get { return name_; }
            set { name_ = value; }
        }

        public DGGuildAddMemberPacket Clone() { return new DGGuildAddMemberPacket(this); }

        public DGGuildAddMemberPacket(DGGuildAddMemberPacket other) : this()
        {
            guild_id_ = other.guild_id_;
            pid_ = other.pid_;
            grade_ = other.grade_;
            is_general_ = other.is_general_;
            job_ = other.job_;
            level_ = other.level_;
            offer_ = other.offer_;
            name_ = other.name_;
        }

        public override bool Equals(object other) { return Equals(other as DGGuildAddMemberPacket); }
        
        public bool Equals(DGGuildAddMemberPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(DGGuildAddMemberPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
