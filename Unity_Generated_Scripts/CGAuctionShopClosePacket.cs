// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGAuctionShopClosePacket : IMessage<CGAuctionShopClosePacket>
    {
        private static readonly MessageParser<CGAuctionShopClosePacket> _parser = new MessageParser<CGAuctionShopClosePacket>(() => new CGAuctionShopClosePacket());
        
        public static MessageParser<CGAuctionShopClosePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGAuctionShopClosePacket() { OnConstruction(); }

        partial void OnConstruction();

        private bool has_items_;
        public bool HasItems
        {
            get { return has_items_; }
            set { has_items_ = value; }
        }

        public CGAuctionShopClosePacket Clone() { return new CGAuctionShopClosePacket(this); }

        public CGAuctionShopClosePacket(CGAuctionShopClosePacket other) : this()
        {
            has_items_ = other.has_items_;
        }

        public override bool Equals(object other) { return Equals(other as CGAuctionShopClosePacket); }
        
        public bool Equals(CGAuctionShopClosePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGAuctionShopClosePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
