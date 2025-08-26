// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCGuildGradePacket : IMessage<GCGuildGradePacket>
    {
        private static readonly MessageParser<GCGuildGradePacket> _parser = new MessageParser<GCGuildGradePacket>(() => new GCGuildGradePacket());
        
        public static MessageParser<GCGuildGradePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCGuildGradePacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint index_;
        public uint Index
        {
            get { return index_; }
            set { index_ = value; }
        }

        private Google.Protobuf.ByteString name_;
        public Google.Protobuf.ByteString Name
        {
            get { return name_; }
            set { name_ = value; }
        }

        private uint auth_flag_;
        public uint AuthFlag
        {
            get { return auth_flag_; }
            set { auth_flag_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<GradeData> grades_ = new Google.Protobuf.Collections.RepeatedField<GradeData>();
        public Google.Protobuf.Collections.RepeatedField<GradeData> Grades { get { return grades_; } }

        public GCGuildGradePacket Clone() { return new GCGuildGradePacket(this); }

        public GCGuildGradePacket(GCGuildGradePacket other) : this()
        {
            index_ = other.index_;
            name_ = other.name_;
            auth_flag_ = other.auth_flag_;
            grades_.Add(other.grades_);
        }

        public override bool Equals(object other) { return Equals(other as GCGuildGradePacket); }
        
        public bool Equals(GCGuildGradePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCGuildGradePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
