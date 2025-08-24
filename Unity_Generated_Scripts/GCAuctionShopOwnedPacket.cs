// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCAuctionShopOwnedPacket : IMessage<GCAuctionShopOwnedPacket>
    {
        private static readonly MessageParser<GCAuctionShopOwnedPacket> _parser = new MessageParser<GCAuctionShopOwnedPacket>(() => new GCAuctionShopOwnedPacket());
        
        public static MessageParser<GCAuctionShopOwnedPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCAuctionShopOwnedPacket() { OnConstruction(); }

        partial void OnConstruction();

        private bool owned_;
        public bool Owned
        {
            get { return owned_; }
            set { owned_ = value; }
        }

        public GCAuctionShopOwnedPacket Clone() { return new GCAuctionShopOwnedPacket(this); }

        public GCAuctionShopOwnedPacket(GCAuctionShopOwnedPacket other) : this()
        {
            owned_ = other.owned_;
        }

        public override bool Equals(object other) { return Equals(other as GCAuctionShopOwnedPacket); }
        
        public bool Equals(GCAuctionShopOwnedPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCAuctionShopOwnedPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
