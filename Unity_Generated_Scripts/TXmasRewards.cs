// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class TXmasRewards : IMessage<TXmasRewards>
    {
        private static readonly MessageParser<TXmasRewards> _parser = new MessageParser<TXmasRewards>(() => new TXmasRewards());
        
        public static MessageParser<TXmasRewards> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public TXmasRewards() { OnConstruction(); }

        partial void OnConstruction();

        private uint day_;
        public uint Day
        {
            get { return day_; }
            set { day_ = value; }
        }

        private uint vnum_;
        public uint Vnum
        {
            get { return vnum_; }
            set { vnum_ = value; }
        }

        private uint count_;
        public uint Count
        {
            get { return count_; }
            set { count_ = value; }
        }

        public TXmasRewards Clone() { return new TXmasRewards(this); }

        public TXmasRewards(TXmasRewards other) : this()
        {
            day_ = other.day_;
            vnum_ = other.vnum_;
            count_ = other.count_;
        }

        public override bool Equals(object other) { return Equals(other as TXmasRewards); }
        
        public bool Equals(TXmasRewards other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(TXmasRewards other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
