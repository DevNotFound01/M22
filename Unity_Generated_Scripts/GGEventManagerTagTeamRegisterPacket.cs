// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GGEventManagerTagTeamRegisterPacket : IMessage<GGEventManagerTagTeamRegisterPacket>
    {
        private static readonly MessageParser<GGEventManagerTagTeamRegisterPacket> _parser = new MessageParser<GGEventManagerTagTeamRegisterPacket>(() => new GGEventManagerTagTeamRegisterPacket());
        
        public static MessageParser<GGEventManagerTagTeamRegisterPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GGEventManagerTagTeamRegisterPacket() { OnConstruction(); }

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

        public GGEventManagerTagTeamRegisterPacket Clone() { return new GGEventManagerTagTeamRegisterPacket(this); }

        public GGEventManagerTagTeamRegisterPacket(GGEventManagerTagTeamRegisterPacket other) : this()
        {
            pid1_ = other.pid1_;
            pid2_ = other.pid2_;
            groupidx_ = other.groupidx_;
        }

        public override bool Equals(object other) { return Equals(other as GGEventManagerTagTeamRegisterPacket); }
        
        public bool Equals(GGEventManagerTagTeamRegisterPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GGEventManagerTagTeamRegisterPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
