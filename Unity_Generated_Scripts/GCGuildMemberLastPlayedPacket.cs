// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCGuildMemberLastPlayedPacket : IMessage<GCGuildMemberLastPlayedPacket>
    {
        private static readonly MessageParser<GCGuildMemberLastPlayedPacket> _parser = new MessageParser<GCGuildMemberLastPlayedPacket>(() => new GCGuildMemberLastPlayedPacket());
        
        public static MessageParser<GCGuildMemberLastPlayedPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCGuildMemberLastPlayedPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint pid_;
        public uint Pid
        {
            get { return pid_; }
            set { pid_ = value; }
        }

        private uint timestamp_;
        public uint Timestamp
        {
            get { return timestamp_; }
            set { timestamp_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<MemberInfo> members_ = new Google.Protobuf.Collections.RepeatedField<MemberInfo>();
        public Google.Protobuf.Collections.RepeatedField<MemberInfo> Members { get { return members_; } }

        public GCGuildMemberLastPlayedPacket Clone() { return new GCGuildMemberLastPlayedPacket(this); }

        public GCGuildMemberLastPlayedPacket(GCGuildMemberLastPlayedPacket other) : this()
        {
            pid_ = other.pid_;
            timestamp_ = other.timestamp_;
            members_.Add(other.members_);
        }

        public override bool Equals(object other) { return Equals(other as GCGuildMemberLastPlayedPacket); }
        
        public bool Equals(GCGuildMemberLastPlayedPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCGuildMemberLastPlayedPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
