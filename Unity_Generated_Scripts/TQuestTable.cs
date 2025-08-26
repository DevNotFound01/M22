// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace 
{
    public sealed partial class TQuestTable : IMessage<TQuestTable>
    {
        private static readonly MessageParser<TQuestTable> _parser = new MessageParser<TQuestTable>(() => new TQuestTable());
        
        public static MessageParser<TQuestTable> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public TQuestTable() { OnConstruction(); }

        partial void OnConstruction();

        private uint pid_;
        public uint Pid
        {
            get { return pid_; }
            set { pid_ = value; }
        }

        private Google.Protobuf.ByteString name_;
        public Google.Protobuf.ByteString Name
        {
            get { return name_; }
            set { name_ = value; }
        }

        private Google.Protobuf.ByteString state_;
        public Google.Protobuf.ByteString State
        {
            get { return state_; }
            set { state_ = value; }
        }

        private int value_;
        public int Value
        {
            get { return value_; }
            set { value_ = value; }
        }

        public TQuestTable Clone() { return new TQuestTable(this); }

        public TQuestTable(TQuestTable other) : this()
        {
            pid_ = other.pid_;
            name_ = other.name_;
            state_ = other.state_;
            value_ = other.value_;
        }

        public override bool Equals(object other) { return Equals(other as TQuestTable); }
        
        public bool Equals(TQuestTable other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(TQuestTable other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
