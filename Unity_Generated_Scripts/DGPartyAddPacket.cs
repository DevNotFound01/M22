// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class DGPartyAddPacket : IMessage<DGPartyAddPacket>
    {
        private static readonly MessageParser<DGPartyAddPacket> _parser = new MessageParser<DGPartyAddPacket>(() => new DGPartyAddPacket());
        
        public static MessageParser<DGPartyAddPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public DGPartyAddPacket() { OnConstruction(); }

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

        private uint state_;
        public uint State
        {
            get { return state_; }
            set { state_ = value; }
        }

        public DGPartyAddPacket Clone() { return new DGPartyAddPacket(this); }

        public DGPartyAddPacket(DGPartyAddPacket other) : this()
        {
            leader_pid_ = other.leader_pid_;
            pid_ = other.pid_;
            state_ = other.state_;
        }

        public override bool Equals(object other) { return Equals(other as DGPartyAddPacket); }
        
        public bool Equals(DGPartyAddPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(DGPartyAddPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
