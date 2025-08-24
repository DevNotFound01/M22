// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class TItemIDRangeTable : IMessage<TItemIDRangeTable>
    {
        private static readonly MessageParser<TItemIDRangeTable> _parser = new MessageParser<TItemIDRangeTable>(() => new TItemIDRangeTable());
        
        public static MessageParser<TItemIDRangeTable> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public TItemIDRangeTable() { OnConstruction(); }

        partial void OnConstruction();

        private uint min_id_;
        public uint MinId
        {
            get { return min_id_; }
            set { min_id_ = value; }
        }

        private uint max_id_;
        public uint MaxId
        {
            get { return max_id_; }
            set { max_id_ = value; }
        }

        private uint usable_item_id_min_;
        public uint UsableItemIdMin
        {
            get { return usable_item_id_min_; }
            set { usable_item_id_min_ = value; }
        }

        public TItemIDRangeTable Clone() { return new TItemIDRangeTable(this); }

        public TItemIDRangeTable(TItemIDRangeTable other) : this()
        {
            min_id_ = other.min_id_;
            max_id_ = other.max_id_;
            usable_item_id_min_ = other.usable_item_id_min_;
        }

        public override bool Equals(object other) { return Equals(other as TItemIDRangeTable); }
        
        public bool Equals(TItemIDRangeTable other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(TItemIDRangeTable other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
