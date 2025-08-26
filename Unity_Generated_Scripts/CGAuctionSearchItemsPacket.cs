// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGAuctionSearchItemsPacket : IMessage<CGAuctionSearchItemsPacket>
    {
        private static readonly MessageParser<CGAuctionSearchItemsPacket> _parser = new MessageParser<CGAuctionSearchItemsPacket>(() => new CGAuctionSearchItemsPacket());
        
        public static MessageParser<CGAuctionSearchItemsPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGAuctionSearchItemsPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint page_;
        public uint Page
        {
            get { return page_; }
            set { page_ = value; }
        }

        private TDataAuctionSearch options_;
        public TDataAuctionSearch Options
        {
            get { return options_; }
            set { options_ = value; }
        }

        public CGAuctionSearchItemsPacket Clone() { return new CGAuctionSearchItemsPacket(this); }

        public CGAuctionSearchItemsPacket(CGAuctionSearchItemsPacket other) : this()
        {
            page_ = other.page_;
            options_ = other.options_;
        }

        public override bool Equals(object other) { return Equals(other as CGAuctionSearchItemsPacket); }
        
        public bool Equals(CGAuctionSearchItemsPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGAuctionSearchItemsPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
