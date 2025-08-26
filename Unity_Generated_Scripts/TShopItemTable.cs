// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class TShopItemTable : IMessage<TShopItemTable>
    {
        private static readonly MessageParser<TShopItemTable> _parser = new MessageParser<TShopItemTable>(() => new TShopItemTable());
        
        public static MessageParser<TShopItemTable> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public TShopItemTable() { OnConstruction(); }

        partial void OnConstruction();

        private TItemData item_;
        public TItemData Item
        {
            get { return item_; }
            set { item_ = value; }
        }

        private uint display_pos_;
        public uint DisplayPos
        {
            get { return display_pos_; }
            set { display_pos_ = value; }
        }

        private uint price_item_vnum_;
        public uint PriceItemVnum
        {
            get { return price_item_vnum_; }
            set { price_item_vnum_ = value; }
        }

        private Google.Protobuf.ByteString owner_name_;
        public Google.Protobuf.ByteString OwnerName
        {
            get { return owner_name_; }
            set { owner_name_ = value; }
        }

        private uint insertion_time_;
        public uint InsertionTime
        {
            get { return insertion_time_; }
            set { insertion_time_ = value; }
        }

        private uint timeout_time_;
        public uint TimeoutTime
        {
            get { return timeout_time_; }
            set { timeout_time_ = value; }
        }

        private uint auction_type_;
        public uint AuctionType
        {
            get { return auction_type_; }
            set { auction_type_ = value; }
        }

        private uint map_index_;
        public uint MapIndex
        {
            get { return map_index_; }
            set { map_index_ = value; }
        }

        private uint channel_;
        public uint Channel
        {
            get { return channel_; }
            set { channel_ = value; }
        }

        private uint price_item_vnum2_;
        public uint PriceItemVnum2
        {
            get { return price_item_vnum2_; }
            set { price_item_vnum2_ = value; }
        }

        private uint price2_;
        public uint Price2
        {
            get { return price2_; }
            set { price2_ = value; }
        }

        public TShopItemTable Clone() { return new TShopItemTable(this); }

        public TShopItemTable(TShopItemTable other) : this()
        {
            item_ = other.item_;
            display_pos_ = other.display_pos_;
            price_item_vnum_ = other.price_item_vnum_;
            owner_name_ = other.owner_name_;
            insertion_time_ = other.insertion_time_;
            timeout_time_ = other.timeout_time_;
            auction_type_ = other.auction_type_;
            map_index_ = other.map_index_;
            channel_ = other.channel_;
            price_item_vnum2_ = other.price_item_vnum2_;
            price2_ = other.price2_;
        }

        public override bool Equals(object other) { return Equals(other as TShopItemTable); }
        
        public bool Equals(TShopItemTable other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(TShopItemTable other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
