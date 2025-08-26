// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class DGPartySetMemberLevelPacket : IMessage<DGPartySetMemberLevelPacket>
    {
        private static readonly MessageParser<DGPartySetMemberLevelPacket> _parser = new MessageParser<DGPartySetMemberLevelPacket>(() => new DGPartySetMemberLevelPacket());
        
        public static MessageParser<DGPartySetMemberLevelPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public DGPartySetMemberLevelPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint leader_pid_;
        public uint LeaderPid
        {
            get { return leader_pid_; }
            set { leader_pid_ = value; }
        }

        private uint pid_;
        public uint Pid
        {
            get { return pid_; }
            set { pid_ = value; }
        }

        private uint level_;
        public uint Level
        {
            get { return level_; }
            set { level_ = value; }
        }

        public DGPartySetMemberLevelPacket Clone() { return new DGPartySetMemberLevelPacket(this); }

        public DGPartySetMemberLevelPacket(DGPartySetMemberLevelPacket other) : this()
        {
            leader_pid_ = other.leader_pid_;
            pid_ = other.pid_;
            level_ = other.level_;
        }

        public override bool Equals(object other) { return Equals(other as DGPartySetMemberLevelPacket); }
        
        public bool Equals(DGPartySetMemberLevelPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(DGPartySetMemberLevelPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
