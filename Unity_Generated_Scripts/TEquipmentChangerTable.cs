// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class TEquipmentChangerTable : IMessage<TEquipmentChangerTable>
    {
        private static readonly MessageParser<TEquipmentChangerTable> _parser = new MessageParser<TEquipmentChangerTable>(() => new TEquipmentChangerTable());
        
        public static MessageParser<TEquipmentChangerTable> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public TEquipmentChangerTable() { OnConstruction(); }

        partial void OnConstruction();

        private uint pid_;
        public uint Pid
        {
            get { return pid_; }
            set { pid_ = value; }
        }

        private uint index_;
        public uint Index
        {
            get { return index_; }
            set { index_ = value; }
        }

        private Google.Protobuf.ByteString page_name_;
        public Google.Protobuf.ByteString PageName
        {
            get { return page_name_; }
            set { page_name_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<uint> item_ids_ = new Google.Protobuf.Collections.RepeatedField<uint>();
        public Google.Protobuf.Collections.RepeatedField<uint> ItemIds { get { return item_ids_; } }

        private uint rune_page_;
        public uint RunePage
        {
            get { return rune_page_; }
            set { rune_page_ = value; }
        }

        public TEquipmentChangerTable Clone() { return new TEquipmentChangerTable(this); }

        public TEquipmentChangerTable(TEquipmentChangerTable other) : this()
        {
            pid_ = other.pid_;
            index_ = other.index_;
            page_name_ = other.page_name_;
            item_ids_.Add(other.item_ids_);
            rune_page_ = other.rune_page_;
        }

        public override bool Equals(object other) { return Equals(other as TEquipmentChangerTable); }
        
        public bool Equals(TEquipmentChangerTable other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(TEquipmentChangerTable other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
