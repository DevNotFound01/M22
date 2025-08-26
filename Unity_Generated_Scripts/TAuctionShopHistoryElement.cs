// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class TAuctionShopHistoryElement : IMessage<TAuctionShopHistoryElement>
    {
        private static readonly MessageParser<TAuctionShopHistoryElement> _parser = new MessageParser<TAuctionShopHistoryElement>(() => new TAuctionShopHistoryElement());
        
        public static MessageParser<TAuctionShopHistoryElement> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public TAuctionShopHistoryElement() { OnConstruction(); }

        partial void OnConstruction();

        private uint vnum_;
        public uint Vnum
        {
            get { return vnum_; }
            set { vnum_ = value; }
        }

        private ulong price_;
        public ulong Price
        {
            get { return price_; }
            set { price_ = value; }
        }

        private Google.Protobuf.ByteString buyer_;
        public Google.Protobuf.ByteString Buyer
        {
            get { return buyer_; }
            set { buyer_ = value; }
        }

        private uint date_;
        public uint Date
        {
            get { return date_; }
            set { date_ = value; }
        }

        public TAuctionShopHistoryElement Clone() { return new TAuctionShopHistoryElement(this); }

        public TAuctionShopHistoryElement(TAuctionShopHistoryElement other) : this()
        {
            vnum_ = other.vnum_;
            price_ = other.price_;
            buyer_ = other.buyer_;
            date_ = other.date_;
        }

        public override bool Equals(object other) { return Equals(other as TAuctionShopHistoryElement); }
        
        public bool Equals(TAuctionShopHistoryElement other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(TAuctionShopHistoryElement other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
