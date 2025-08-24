// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GGAuctionRequestAveragePricePacket : IMessage<GGAuctionRequestAveragePricePacket>
    {
        private static readonly MessageParser<GGAuctionRequestAveragePricePacket> _parser = new MessageParser<GGAuctionRequestAveragePricePacket>(() => new GGAuctionRequestAveragePricePacket());
        
        public static MessageParser<GGAuctionRequestAveragePricePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GGAuctionRequestAveragePricePacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint player_id_;
        public uint PlayerId
        {
            get { return player_id_; }
            set { player_id_ = value; }
        }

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

        public GGAuctionRequestAveragePricePacket Clone() { return new GGAuctionRequestAveragePricePacket(this); }

        public GGAuctionRequestAveragePricePacket(GGAuctionRequestAveragePricePacket other) : this()
        {
            player_id_ = other.player_id_;
            requestor_ = other.requestor_;
            vnum_ = other.vnum_;
            count_ = other.count_;
        }

        public override bool Equals(object other) { return Equals(other as GGAuctionRequestAveragePricePacket); }
        
        public bool Equals(GGAuctionRequestAveragePricePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GGAuctionRequestAveragePricePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
