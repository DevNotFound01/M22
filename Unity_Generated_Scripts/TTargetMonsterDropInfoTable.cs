// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class TTargetMonsterDropInfoTable : IMessage<TTargetMonsterDropInfoTable>
    {
        private static readonly MessageParser<TTargetMonsterDropInfoTable> _parser = new MessageParser<TTargetMonsterDropInfoTable>(() => new TTargetMonsterDropInfoTable());
        
        public static MessageParser<TTargetMonsterDropInfoTable> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public TTargetMonsterDropInfoTable() { OnConstruction(); }

        partial void OnConstruction();

        private uint level_limit_;
        public uint LevelLimit
        {
            get { return level_limit_; }
            set { level_limit_ = value; }
        }

        private uint item_vnum_;
        public uint ItemVnum
        {
            get { return item_vnum_; }
            set { item_vnum_ = value; }
        }

        private uint item_count_;
        public uint ItemCount
        {
            get { return item_count_; }
            set { item_count_ = value; }
        }

        public TTargetMonsterDropInfoTable Clone() { return new TTargetMonsterDropInfoTable(this); }

        public TTargetMonsterDropInfoTable(TTargetMonsterDropInfoTable other) : this()
        {
            level_limit_ = other.level_limit_;
            item_vnum_ = other.item_vnum_;
            item_count_ = other.item_count_;
        }

        public override bool Equals(object other) { return Equals(other as TTargetMonsterDropInfoTable); }
        
        public bool Equals(TTargetMonsterDropInfoTable other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(TTargetMonsterDropInfoTable other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
