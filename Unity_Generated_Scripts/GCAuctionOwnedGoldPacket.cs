// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCAuctionOwnedGoldPacket : IMessage<GCAuctionOwnedGoldPacket>
    {
        private static readonly MessageParser<GCAuctionOwnedGoldPacket> _parser = new MessageParser<GCAuctionOwnedGoldPacket>(() => new GCAuctionOwnedGoldPacket());
        
        public static MessageParser<GCAuctionOwnedGoldPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCAuctionOwnedGoldPacket() { OnConstruction(); }

        partial void OnConstruction();

        private ulong gold_;
        public ulong Gold
        {
            get { return gold_; }
            set { gold_ = value; }
        }

        public GCAuctionOwnedGoldPacket Clone() { return new GCAuctionOwnedGoldPacket(this); }

        public GCAuctionOwnedGoldPacket(GCAuctionOwnedGoldPacket other) : this()
        {
            gold_ = other.gold_;
        }

        public override bool Equals(object other) { return Equals(other as GCAuctionOwnedGoldPacket); }
        
        public bool Equals(GCAuctionOwnedGoldPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCAuctionOwnedGoldPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
