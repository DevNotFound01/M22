// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GGAuctionAnswerMarkShopPacket : IMessage<GGAuctionAnswerMarkShopPacket>
    {
        private static readonly MessageParser<GGAuctionAnswerMarkShopPacket> _parser = new MessageParser<GGAuctionAnswerMarkShopPacket>(() => new GGAuctionAnswerMarkShopPacket());
        
        public static MessageParser<GGAuctionAnswerMarkShopPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GGAuctionAnswerMarkShopPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint pid_;
        public uint Pid
        {
            get { return pid_; }
            set { pid_ = value; }
        }

        private uint owner_id_;
        public uint OwnerId
        {
            get { return owner_id_; }
            set { owner_id_ = value; }
        }

        public GGAuctionAnswerMarkShopPacket Clone() { return new GGAuctionAnswerMarkShopPacket(this); }

        public GGAuctionAnswerMarkShopPacket(GGAuctionAnswerMarkShopPacket other) : this()
        {
            pid_ = other.pid_;
            owner_id_ = other.owner_id_;
        }

        public override bool Equals(object other) { return Equals(other as GGAuctionAnswerMarkShopPacket); }
        
        public bool Equals(GGAuctionAnswerMarkShopPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GGAuctionAnswerMarkShopPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
