// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGGuildChangeMemberGradePacket : IMessage<CGGuildChangeMemberGradePacket>
    {
        private static readonly MessageParser<CGGuildChangeMemberGradePacket> _parser = new MessageParser<CGGuildChangeMemberGradePacket>(() => new CGGuildChangeMemberGradePacket());
        
        public static MessageParser<CGGuildChangeMemberGradePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGGuildChangeMemberGradePacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint pid_;
        public uint Pid
        {
            get { return pid_; }
            set { pid_ = value; }
        }

        private uint grade_;
        public uint Grade
        {
            get { return grade_; }
            set { grade_ = value; }
        }

        public CGGuildChangeMemberGradePacket Clone() { return new CGGuildChangeMemberGradePacket(this); }

        public CGGuildChangeMemberGradePacket(CGGuildChangeMemberGradePacket other) : this()
        {
            pid_ = other.pid_;
            grade_ = other.grade_;
        }

        public override bool Equals(object other) { return Equals(other as CGGuildChangeMemberGradePacket); }
        
        public bool Equals(CGGuildChangeMemberGradePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGGuildChangeMemberGradePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
