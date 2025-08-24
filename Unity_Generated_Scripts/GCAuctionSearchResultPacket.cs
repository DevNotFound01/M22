// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCAuctionSearchResultPacket : IMessage<GCAuctionSearchResultPacket>
    {
        private static readonly MessageParser<GCAuctionSearchResultPacket> _parser = new MessageParser<GCAuctionSearchResultPacket>(() => new GCAuctionSearchResultPacket());
        
        public static MessageParser<GCAuctionSearchResultPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCAuctionSearchResultPacket() { OnConstruction(); }

        partial void OnConstruction();

        private int page_;
        public int Page
        {
            get { return page_; }
            set { page_ = value; }
        }

        private int max_page_;
        public int MaxPage
        {
            get { return max_page_; }
            set { max_page_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<TShopItemTable> items_ = new Google.Protobuf.Collections.RepeatedField<TShopItemTable>();
        public Google.Protobuf.Collections.RepeatedField<TShopItemTable> Items { get { return items_; } }

        public GCAuctionSearchResultPacket Clone() { return new GCAuctionSearchResultPacket(this); }

        public GCAuctionSearchResultPacket(GCAuctionSearchResultPacket other) : this()
        {
            page_ = other.page_;
            max_page_ = other.max_page_;
            items_.Add(other.items_);
        }

        public override bool Equals(object other) { return Equals(other as GCAuctionSearchResultPacket); }
        
        public bool Equals(GCAuctionSearchResultPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCAuctionSearchResultPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
