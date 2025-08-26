// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GDPartyAddPacket : IMessage<GDPartyAddPacket>
    {
        private static readonly MessageParser<GDPartyAddPacket> _parser = new MessageParser<GDPartyAddPacket>(() => new GDPartyAddPacket());
        
        public static MessageParser<GDPartyAddPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GDPartyAddPacket() { OnConstruction(); }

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

        public GDPartyAddPacket Clone() { return new GDPartyAddPacket(this); }

        public GDPartyAddPacket(GDPartyAddPacket other) : this()
        {
            leader_pid_ = other.leader_pid_;
            pid_ = other.pid_;
            state_ = other.state_;
        }

        public override bool Equals(object other) { return Equals(other as GDPartyAddPacket); }
        
        public bool Equals(GDPartyAddPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GDPartyAddPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
