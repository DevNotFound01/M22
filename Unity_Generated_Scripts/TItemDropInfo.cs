// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class TItemDropInfo : IMessage<TItemDropInfo>
    {
        private static readonly MessageParser<TItemDropInfo> _parser = new MessageParser<TItemDropInfo>(() => new TItemDropInfo());
        
        public static MessageParser<TItemDropInfo> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public TItemDropInfo() { OnConstruction(); }

        partial void OnConstruction();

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

        private int min_level_;
        public int MinLevel
        {
            get { return min_level_; }
            set { min_level_ = value; }
        }

        private int max_level_;
        public int MaxLevel
        {
            get { return max_level_; }
            set { max_level_ = value; }
        }

        public TItemDropInfo Clone() { return new TItemDropInfo(this); }

        public TItemDropInfo(TItemDropInfo other) : this()
        {
            vnum_ = other.vnum_;
            count_ = other.count_;
            min_level_ = other.min_level_;
            max_level_ = other.max_level_;
        }

        public override bool Equals(object other) { return Equals(other as TItemDropInfo); }
        
        public bool Equals(TItemDropInfo other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(TItemDropInfo other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
