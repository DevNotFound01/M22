// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class TGuildMemberInfo : IMessage<TGuildMemberInfo>
    {
        private static readonly MessageParser<TGuildMemberInfo> _parser = new MessageParser<TGuildMemberInfo>(() => new TGuildMemberInfo());
        
        public static MessageParser<TGuildMemberInfo> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public TGuildMemberInfo() { OnConstruction(); }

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

        private bool is_general_;
        public bool IsGeneral
        {
            get { return is_general_; }
            set { is_general_ = value; }
        }

        private uint job_;
        public uint Job
        {
            get { return job_; }
            set { job_ = value; }
        }

        private uint level_;
        public uint Level
        {
            get { return level_; }
            set { level_ = value; }
        }

        private uint offer_;
        public uint Offer
        {
            get { return offer_; }
            set { offer_ = value; }
        }

        private Google.Protobuf.ByteString name_;
        public Google.Protobuf.ByteString Name
        {
            get { return name_; }
            set { name_ = value; }
        }

        public TGuildMemberInfo Clone() { return new TGuildMemberInfo(this); }

        public TGuildMemberInfo(TGuildMemberInfo other) : this()
        {
            pid_ = other.pid_;
            grade_ = other.grade_;
            is_general_ = other.is_general_;
            job_ = other.job_;
            level_ = other.level_;
            offer_ = other.offer_;
            name_ = other.name_;
        }

        public override bool Equals(object other) { return Equals(other as TGuildMemberInfo); }
        
        public bool Equals(TGuildMemberInfo other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(TGuildMemberInfo other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
