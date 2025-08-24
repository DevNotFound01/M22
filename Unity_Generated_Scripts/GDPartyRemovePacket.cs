// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GDPartyRemovePacket : IMessage<GDPartyRemovePacket>
    {
        private static readonly MessageParser<GDPartyRemovePacket> _parser = new MessageParser<GDPartyRemovePacket>(() => new GDPartyRemovePacket());
        
        public static MessageParser<GDPartyRemovePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GDPartyRemovePacket() { OnConstruction(); }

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

        public GDPartyRemovePacket Clone() { return new GDPartyRemovePacket(this); }

        public GDPartyRemovePacket(GDPartyRemovePacket other) : this()
        {
            leader_pid_ = other.leader_pid_;
            pid_ = other.pid_;
        }

        public override bool Equals(object other) { return Equals(other as GDPartyRemovePacket); }
        
        public bool Equals(GDPartyRemovePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GDPartyRemovePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
