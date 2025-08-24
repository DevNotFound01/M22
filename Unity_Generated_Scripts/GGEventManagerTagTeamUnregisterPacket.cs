// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GGEventManagerTagTeamUnregisterPacket : IMessage<GGEventManagerTagTeamUnregisterPacket>
    {
        private static readonly MessageParser<GGEventManagerTagTeamUnregisterPacket> _parser = new MessageParser<GGEventManagerTagTeamUnregisterPacket>(() => new GGEventManagerTagTeamUnregisterPacket());
        
        public static MessageParser<GGEventManagerTagTeamUnregisterPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GGEventManagerTagTeamUnregisterPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint pid1_;
        public uint Pid1
        {
            get { return pid1_; }
            set { pid1_ = value; }
        }

        private uint pid2_;
        public uint Pid2
        {
            get { return pid2_; }
            set { pid2_ = value; }
        }

        private uint groupidx_;
        public uint Groupidx
        {
            get { return groupidx_; }
            set { groupidx_ = value; }
        }

        public GGEventManagerTagTeamUnregisterPacket Clone() { return new GGEventManagerTagTeamUnregisterPacket(this); }

        public GGEventManagerTagTeamUnregisterPacket(GGEventManagerTagTeamUnregisterPacket other) : this()
        {
            pid1_ = other.pid1_;
            pid2_ = other.pid2_;
            groupidx_ = other.groupidx_;
        }

        public override bool Equals(object other) { return Equals(other as GGEventManagerTagTeamUnregisterPacket); }
        
        public bool Equals(GGEventManagerTagTeamUnregisterPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GGEventManagerTagTeamUnregisterPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
