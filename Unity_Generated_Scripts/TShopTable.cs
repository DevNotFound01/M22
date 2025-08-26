// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class TShopTable : IMessage<TShopTable>
    {
        private static readonly MessageParser<TShopTable> _parser = new MessageParser<TShopTable>(() => new TShopTable());
        
        public static MessageParser<TShopTable> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public TShopTable() { OnConstruction(); }

        partial void OnConstruction();

        private uint vnum_;
        public uint Vnum
        {
            get { return vnum_; }
            set { vnum_ = value; }
        }

        private uint npc_vnum_;
        public uint NpcVnum
        {
            get { return npc_vnum_; }
            set { npc_vnum_ = value; }
        }

        private uint item_count_;
        public uint ItemCount
        {
            get { return item_count_; }
            set { item_count_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<TShopItemTable> items_ = new Google.Protobuf.Collections.RepeatedField<TShopItemTable>();
        public Google.Protobuf.Collections.RepeatedField<TShopItemTable> Items { get { return items_; } }

        public TShopTable Clone() { return new TShopTable(this); }

        public TShopTable(TShopTable other) : this()
        {
            vnum_ = other.vnum_;
            npc_vnum_ = other.npc_vnum_;
            item_count_ = other.item_count_;
            items_.Add(other.items_);
        }

        public override bool Equals(object other) { return Equals(other as TShopTable); }
        
        public bool Equals(TShopTable other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(TShopTable other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
