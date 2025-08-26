// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGGuildChangeGradeNamePacket : IMessage<CGGuildChangeGradeNamePacket>
    {
        private static readonly MessageParser<CGGuildChangeGradeNamePacket> _parser = new MessageParser<CGGuildChangeGradeNamePacket>(() => new CGGuildChangeGradeNamePacket());
        
        public static MessageParser<CGGuildChangeGradeNamePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGGuildChangeGradeNamePacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint grade_;
        public uint Grade
        {
            get { return grade_; }
            set { grade_ = value; }
        }

        private Google.Protobuf.ByteString gradename_;
        public Google.Protobuf.ByteString Gradename
        {
            get { return gradename_; }
            set { gradename_ = value; }
        }

        public CGGuildChangeGradeNamePacket Clone() { return new CGGuildChangeGradeNamePacket(this); }

        public CGGuildChangeGradeNamePacket(CGGuildChangeGradeNamePacket other) : this()
        {
            grade_ = other.grade_;
            gradename_ = other.gradename_;
        }

        public override bool Equals(object other) { return Equals(other as CGGuildChangeGradeNamePacket); }
        
        public bool Equals(CGGuildChangeGradeNamePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGGuildChangeGradeNamePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
