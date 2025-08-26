// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGAuctionExtendedSearchItemsPacket : IMessage<CGAuctionExtendedSearchItemsPacket>
    {
        private static readonly MessageParser<CGAuctionExtendedSearchItemsPacket> _parser = new MessageParser<CGAuctionExtendedSearchItemsPacket>(() => new CGAuctionExtendedSearchItemsPacket());
        
        public static MessageParser<CGAuctionExtendedSearchItemsPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGAuctionExtendedSearchItemsPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint page_;
        public uint Page
        {
            get { return page_; }
            set { page_ = value; }
        }

        private TExtendedDataAuctionSearch options_;
        public TExtendedDataAuctionSearch Options
        {
            get { return options_; }
            set { options_ = value; }
        }

        public CGAuctionExtendedSearchItemsPacket Clone() { return new CGAuctionExtendedSearchItemsPacket(this); }

        public CGAuctionExtendedSearchItemsPacket(CGAuctionExtendedSearchItemsPacket other) : this()
        {
            page_ = other.page_;
            options_ = other.options_;
        }

        public override bool Equals(object other) { return Equals(other as CGAuctionExtendedSearchItemsPacket); }
        
        public bool Equals(CGAuctionExtendedSearchItemsPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGAuctionExtendedSearchItemsPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
