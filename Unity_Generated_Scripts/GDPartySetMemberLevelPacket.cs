// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GDPartySetMemberLevelPacket : IMessage<GDPartySetMemberLevelPacket>
    {
        private static readonly MessageParser<GDPartySetMemberLevelPacket> _parser = new MessageParser<GDPartySetMemberLevelPacket>(() => new GDPartySetMemberLevelPacket());
        
        public static MessageParser<GDPartySetMemberLevelPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GDPartySetMemberLevelPacket() { OnConstruction(); }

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

        public GDPartySetMemberLevelPacket Clone() { return new GDPartySetMemberLevelPacket(this); }

        public GDPartySetMemberLevelPacket(GDPartySetMemberLevelPacket other) : this()
        {
            leader_pid_ = other.leader_pid_;
            pid_ = other.pid_;
            level_ = other.level_;
        }

        public override bool Equals(object other) { return Equals(other as GDPartySetMemberLevelPacket); }
        
        public bool Equals(GDPartySetMemberLevelPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GDPartySetMemberLevelPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
