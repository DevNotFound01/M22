// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGAuctionTakeGoldPacket : IMessage<CGAuctionTakeGoldPacket>
    {
        private static readonly MessageParser<CGAuctionTakeGoldPacket> _parser = new MessageParser<CGAuctionTakeGoldPacket>(() => new CGAuctionTakeGoldPacket());
        
        public static MessageParser<CGAuctionTakeGoldPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGAuctionTakeGoldPacket() { OnConstruction(); }

        partial void OnConstruction();

        private ulong gold_;
        public ulong Gold
        {
            get { return gold_; }
            set { gold_ = value; }
        }

        public CGAuctionTakeGoldPacket Clone() { return new CGAuctionTakeGoldPacket(this); }

        public CGAuctionTakeGoldPacket(CGAuctionTakeGoldPacket other) : this()
        {
            gold_ = other.gold_;
        }

        public override bool Equals(object other) { return Equals(other as CGAuctionTakeGoldPacket); }
        
        public bool Equals(CGAuctionTakeGoldPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGAuctionTakeGoldPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
