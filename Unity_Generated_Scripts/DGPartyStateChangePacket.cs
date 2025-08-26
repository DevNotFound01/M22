// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class DGPartyStateChangePacket : IMessage<DGPartyStateChangePacket>
    {
        private static readonly MessageParser<DGPartyStateChangePacket> _parser = new MessageParser<DGPartyStateChangePacket>(() => new DGPartyStateChangePacket());
        
        public static MessageParser<DGPartyStateChangePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public DGPartyStateChangePacket() { OnConstruction(); }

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

        private uint role_;
        public uint Role
        {
            get { return role_; }
            set { role_ = value; }
        }

        private bool flag_;
        public bool Flag
        {
            get { return flag_; }
            set { flag_ = value; }
        }

        public DGPartyStateChangePacket Clone() { return new DGPartyStateChangePacket(this); }

        public DGPartyStateChangePacket(DGPartyStateChangePacket other) : this()
        {
            leader_pid_ = other.leader_pid_;
            pid_ = other.pid_;
            role_ = other.role_;
            flag_ = other.flag_;
        }

        public override bool Equals(object other) { return Equals(other as DGPartyStateChangePacket); }
        
        public bool Equals(DGPartyStateChangePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(DGPartyStateChangePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
