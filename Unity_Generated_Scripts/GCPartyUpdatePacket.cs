// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCPartyUpdatePacket : IMessage<GCPartyUpdatePacket>
    {
        private static readonly MessageParser<GCPartyUpdatePacket> _parser = new MessageParser<GCPartyUpdatePacket>(() => new GCPartyUpdatePacket());
        
        public static MessageParser<GCPartyUpdatePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCPartyUpdatePacket() { OnConstruction(); }

        partial void OnConstruction();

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

        private uint percent_hp_;
        public uint PercentHp
        {
            get { return percent_hp_; }
            set { percent_hp_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<int> affects_ = new Google.Protobuf.Collections.RepeatedField<int>();
        public Google.Protobuf.Collections.RepeatedField<int> Affects { get { return affects_; } }

        private bool leader_;
        public bool Leader
        {
            get { return leader_; }
            set { leader_ = value; }
        }

        public GCPartyUpdatePacket Clone() { return new GCPartyUpdatePacket(this); }

        public GCPartyUpdatePacket(GCPartyUpdatePacket other) : this()
        {
            pid_ = other.pid_;
            role_ = other.role_;
            percent_hp_ = other.percent_hp_;
            affects_.Add(other.affects_);
            leader_ = other.leader_;
        }

        public override bool Equals(object other) { return Equals(other as GCPartyUpdatePacket); }
        
        public bool Equals(GCPartyUpdatePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCPartyUpdatePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
