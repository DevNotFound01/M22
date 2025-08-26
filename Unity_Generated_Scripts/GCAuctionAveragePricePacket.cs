// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCAuctionAveragePricePacket : IMessage<GCAuctionAveragePricePacket>
    {
        private static readonly MessageParser<GCAuctionAveragePricePacket> _parser = new MessageParser<GCAuctionAveragePricePacket>(() => new GCAuctionAveragePricePacket());
        
        public static MessageParser<GCAuctionAveragePricePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCAuctionAveragePricePacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint requestor_;
        public uint Requestor
        {
            get { return requestor_; }
            set { requestor_ = value; }
        }

        private ulong price_;
        public ulong Price
        {
            get { return price_; }
            set { price_ = value; }
        }

        public GCAuctionAveragePricePacket Clone() { return new GCAuctionAveragePricePacket(this); }

        public GCAuctionAveragePricePacket(GCAuctionAveragePricePacket other) : this()
        {
            requestor_ = other.requestor_;
            price_ = other.price_;
        }

        public override bool Equals(object other) { return Equals(other as GCAuctionAveragePricePacket); }
        
        public bool Equals(GCAuctionAveragePricePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCAuctionAveragePricePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
