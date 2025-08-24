// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGAuctionRequestAveragePricePacket : IMessage<CGAuctionRequestAveragePricePacket>
    {
        private static readonly MessageParser<CGAuctionRequestAveragePricePacket> _parser = new MessageParser<CGAuctionRequestAveragePricePacket>(() => new CGAuctionRequestAveragePricePacket());
        
        public static MessageParser<CGAuctionRequestAveragePricePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGAuctionRequestAveragePricePacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint requestor_;
        public uint Requestor
        {
            get { return requestor_; }
            set { requestor_ = value; }
        }

        private uint vnum_;
        public uint Vnum
        {
            get { return vnum_; }
            set { vnum_ = value; }
        }

        private uint count_;
        public uint Count
        {
            get { return count_; }
            set { count_ = value; }
        }

        public CGAuctionRequestAveragePricePacket Clone() { return new CGAuctionRequestAveragePricePacket(this); }

        public CGAuctionRequestAveragePricePacket(CGAuctionRequestAveragePricePacket other) : this()
        {
            requestor_ = other.requestor_;
            vnum_ = other.vnum_;
            count_ = other.count_;
        }

        public override bool Equals(object other) { return Equals(other as CGAuctionRequestAveragePricePacket); }
        
        public bool Equals(CGAuctionRequestAveragePricePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGAuctionRequestAveragePricePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
