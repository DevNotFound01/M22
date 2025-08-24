// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class TEquipmentPageInfo : IMessage<TEquipmentPageInfo>
    {
        private static readonly MessageParser<TEquipmentPageInfo> _parser = new MessageParser<TEquipmentPageInfo>(() => new TEquipmentPageInfo());
        
        public static MessageParser<TEquipmentPageInfo> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public TEquipmentPageInfo() { OnConstruction(); }

        partial void OnConstruction();

        private Google.Protobuf.ByteString page_name_;
        public Google.Protobuf.ByteString PageName
        {
            get { return page_name_; }
            set { page_name_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<int> item_cells_ = new Google.Protobuf.Collections.RepeatedField<int>();
        public Google.Protobuf.Collections.RepeatedField<int> ItemCells { get { return item_cells_; } }

        private uint rune_page_;
        public uint RunePage
        {
            get { return rune_page_; }
            set { rune_page_ = value; }
        }

        public TEquipmentPageInfo Clone() { return new TEquipmentPageInfo(this); }

        public TEquipmentPageInfo(TEquipmentPageInfo other) : this()
        {
            page_name_ = other.page_name_;
            item_cells_.Add(other.item_cells_);
            rune_page_ = other.rune_page_;
        }

        public override bool Equals(object other) { return Equals(other as TEquipmentPageInfo); }
        
        public bool Equals(TEquipmentPageInfo other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(TEquipmentPageInfo other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
