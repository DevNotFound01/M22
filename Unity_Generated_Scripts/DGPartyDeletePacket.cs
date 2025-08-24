// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class DGPartyDeletePacket : IMessage<DGPartyDeletePacket>
    {
        private static readonly MessageParser<DGPartyDeletePacket> _parser = new MessageParser<DGPartyDeletePacket>(() => new DGPartyDeletePacket());
        
        public static MessageParser<DGPartyDeletePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public DGPartyDeletePacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint leader_pid_;
        public uint LeaderPid
        {
            get { return leader_pid_; }
            set { leader_pid_ = value; }
        }

        public DGPartyDeletePacket Clone() { return new DGPartyDeletePacket(this); }

        public DGPartyDeletePacket(DGPartyDeletePacket other) : this()
        {
            leader_pid_ = other.leader_pid_;
        }

        public override bool Equals(object other) { return Equals(other as DGPartyDeletePacket); }
        
        public bool Equals(DGPartyDeletePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(DGPartyDeletePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
