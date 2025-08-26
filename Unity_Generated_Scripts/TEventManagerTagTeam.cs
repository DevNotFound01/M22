// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class TEventManagerTagTeam : IMessage<TEventManagerTagTeam>
    {
        private static readonly MessageParser<TEventManagerTagTeam> _parser = new MessageParser<TEventManagerTagTeam>(() => new TEventManagerTagTeam());
        
        public static MessageParser<TEventManagerTagTeam> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public TEventManagerTagTeam() { OnConstruction(); }

        partial void OnConstruction();

        private uint pid1_;
        public uint Pid1
        {
            get { return pid1_; }
            set { pid1_ = value; }
        }

        private Google.Protobuf.ByteString name1_;
        public Google.Protobuf.ByteString Name1
        {
            get { return name1_; }
            set { name1_ = value; }
        }

        private uint pid2_;
        public uint Pid2
        {
            get { return pid2_; }
            set { pid2_ = value; }
        }

        private Google.Protobuf.ByteString name2_;
        public Google.Protobuf.ByteString Name2
        {
            get { return name2_; }
            set { name2_ = value; }
        }

        public TEventManagerTagTeam Clone() { return new TEventManagerTagTeam(this); }

        public TEventManagerTagTeam(TEventManagerTagTeam other) : this()
        {
            pid1_ = other.pid1_;
            name1_ = other.name1_;
            pid2_ = other.pid2_;
            name2_ = other.name2_;
        }

        public override bool Equals(object other) { return Equals(other as TEventManagerTagTeam); }
        
        public bool Equals(TEventManagerTagTeam other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(TEventManagerTagTeam other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
