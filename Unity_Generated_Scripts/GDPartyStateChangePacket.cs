// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GDPartyStateChangePacket : IMessage<GDPartyStateChangePacket>
    {
        private static readonly MessageParser<GDPartyStateChangePacket> _parser = new MessageParser<GDPartyStateChangePacket>(() => new GDPartyStateChangePacket());
        
        public static MessageParser<GDPartyStateChangePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GDPartyStateChangePacket() { OnConstruction(); }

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

        public GDPartyStateChangePacket Clone() { return new GDPartyStateChangePacket(this); }

        public GDPartyStateChangePacket(GDPartyStateChangePacket other) : this()
        {
            leader_pid_ = other.leader_pid_;
            pid_ = other.pid_;
            role_ = other.role_;
            flag_ = other.flag_;
        }

        public override bool Equals(object other) { return Equals(other as GDPartyStateChangePacket); }
        
        public bool Equals(GDPartyStateChangePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GDPartyStateChangePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
