// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class TItemAttrTable : IMessage<TItemAttrTable>
    {
        private static readonly MessageParser<TItemAttrTable> _parser = new MessageParser<TItemAttrTable>(() => new TItemAttrTable());
        
        public static MessageParser<TItemAttrTable> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public TItemAttrTable() { OnConstruction(); }

        partial void OnConstruction();

        private Google.Protobuf.ByteString apply_;
        public Google.Protobuf.ByteString Apply
        {
            get { return apply_; }
            set { apply_ = value; }
        }

        private uint apply_index_;
        public uint ApplyIndex
        {
            get { return apply_index_; }
            set { apply_index_ = value; }
        }

        private uint prob_;
        public uint Prob
        {
            get { return prob_; }
            set { prob_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<int> values_ = new Google.Protobuf.Collections.RepeatedField<int>();
        public Google.Protobuf.Collections.RepeatedField<int> Values { get { return values_; } }

        private readonly Google.Protobuf.Collections.RepeatedField<uint> max_level_by_set_ = new Google.Protobuf.Collections.RepeatedField<uint>();
        public Google.Protobuf.Collections.RepeatedField<uint> MaxLevelBySet { get { return max_level_by_set_; } }

        public TItemAttrTable Clone() { return new TItemAttrTable(this); }

        public TItemAttrTable(TItemAttrTable other) : this()
        {
            apply_ = other.apply_;
            apply_index_ = other.apply_index_;
            prob_ = other.prob_;
            values_.Add(other.values_);
            max_level_by_set_.Add(other.max_level_by_set_);
        }

        public override bool Equals(object other) { return Equals(other as TItemAttrTable); }
        
        public bool Equals(TItemAttrTable other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(TItemAttrTable other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
