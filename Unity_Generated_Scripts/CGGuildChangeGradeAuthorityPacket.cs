// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGGuildChangeGradeAuthorityPacket : IMessage<CGGuildChangeGradeAuthorityPacket>
    {
        private static readonly MessageParser<CGGuildChangeGradeAuthorityPacket> _parser = new MessageParser<CGGuildChangeGradeAuthorityPacket>(() => new CGGuildChangeGradeAuthorityPacket());
        
        public static MessageParser<CGGuildChangeGradeAuthorityPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGGuildChangeGradeAuthorityPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint grade_;
        public uint Grade
        {
            get { return grade_; }
            set { grade_ = value; }
        }

        private uint authority_;
        public uint Authority
        {
            get { return authority_; }
            set { authority_ = value; }
        }

        public CGGuildChangeGradeAuthorityPacket Clone() { return new CGGuildChangeGradeAuthorityPacket(this); }

        public CGGuildChangeGradeAuthorityPacket(CGGuildChangeGradeAuthorityPacket other) : this()
        {
            grade_ = other.grade_;
            authority_ = other.authority_;
        }

        public override bool Equals(object other) { return Equals(other as CGGuildChangeGradeAuthorityPacket); }
        
        public bool Equals(CGGuildChangeGradeAuthorityPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGGuildChangeGradeAuthorityPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
