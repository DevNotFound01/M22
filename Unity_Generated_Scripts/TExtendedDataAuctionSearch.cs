// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class TExtendedDataAuctionSearch : IMessage<TExtendedDataAuctionSearch>
    {
        private static readonly MessageParser<TExtendedDataAuctionSearch> _parser = new MessageParser<TExtendedDataAuctionSearch>(() => new TExtendedDataAuctionSearch());
        
        public static MessageParser<TExtendedDataAuctionSearch> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public TExtendedDataAuctionSearch() { OnConstruction(); }

        partial void OnConstruction();

        private TDataAuctionSearch basic_data_;
        public TDataAuctionSearch BasicData
        {
            get { return basic_data_; }
            set { basic_data_ = value; }
        }

        private uint search_type_;
        public uint SearchType
        {
            get { return search_type_; }
            set { search_type_ = value; }
        }

        private uint level_min_;
        public uint LevelMin
        {
            get { return level_min_; }
            set { level_min_ = value; }
        }

        private uint level_max_;
        public uint LevelMax
        {
            get { return level_max_; }
            set { level_max_ = value; }
        }

        private ulong price_min_;
        public ulong PriceMin
        {
            get { return price_min_; }
            set { price_min_ = value; }
        }

        private ulong price_max_;
        public ulong PriceMax
        {
            get { return price_max_; }
            set { price_max_ = value; }
        }

        private bool is_only_auction_item_;
        public bool IsOnlyAuctionItem
        {
            get { return is_only_auction_item_; }
            set { is_only_auction_item_ = value; }
        }

        private bool is_only_self_item_;
        public bool IsOnlySelfItem
        {
            get { return is_only_self_item_; }
            set { is_only_self_item_ = value; }
        }

        private bool is_single_price_order_;
        public bool IsSinglePriceOrder
        {
            get { return is_single_price_order_; }
            set { is_single_price_order_ = value; }
        }

        private uint sort_order1_;
        public uint SortOrder1
        {
            get { return sort_order1_; }
            set { sort_order1_ = value; }
        }

        private bool sort_order1_reversed_;
        public bool SortOrder1Reversed
        {
            get { return sort_order1_reversed_; }
            set { sort_order1_reversed_ = value; }
        }

        private uint sort_order2_;
        public uint SortOrder2
        {
            get { return sort_order2_; }
            set { sort_order2_ = value; }
        }

        private bool sort_order2_reversed_;
        public bool SortOrder2Reversed
        {
            get { return sort_order2_reversed_; }
            set { sort_order2_reversed_ = value; }
        }

        private uint sort_order3_;
        public uint SortOrder3
        {
            get { return sort_order3_; }
            set { sort_order3_ = value; }
        }

        private bool sort_order3_reversed_;
        public bool SortOrder3Reversed
        {
            get { return sort_order3_reversed_; }
            set { sort_order3_reversed_ = value; }
        }

        public TExtendedDataAuctionSearch Clone() { return new TExtendedDataAuctionSearch(this); }

        public TExtendedDataAuctionSearch(TExtendedDataAuctionSearch other) : this()
        {
            basic_data_ = other.basic_data_;
            search_type_ = other.search_type_;
            level_min_ = other.level_min_;
            level_max_ = other.level_max_;
            price_min_ = other.price_min_;
            price_max_ = other.price_max_;
            is_only_auction_item_ = other.is_only_auction_item_;
            is_only_self_item_ = other.is_only_self_item_;
            is_single_price_order_ = other.is_single_price_order_;
            sort_order1_ = other.sort_order1_;
            sort_order1_reversed_ = other.sort_order1_reversed_;
            sort_order2_ = other.sort_order2_;
            sort_order2_reversed_ = other.sort_order2_reversed_;
            sort_order3_ = other.sort_order3_;
            sort_order3_reversed_ = other.sort_order3_reversed_;
        }

        public override bool Equals(object other) { return Equals(other as TExtendedDataAuctionSearch); }
        
        public bool Equals(TExtendedDataAuctionSearch other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(TExtendedDataAuctionSearch other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
