// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCAuctionShopHistoryPacket : IMessage<GCAuctionShopHistoryPacket>
    {
        private static readonly MessageParser<GCAuctionShopHistoryPacket> _parser = new MessageParser<GCAuctionShopHistoryPacket>(() => new GCAuctionShopHistoryPacket());
        
        public static MessageParser<GCAuctionShopHistoryPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCAuctionShopHistoryPacket() { OnConstruction(); }

        partial void OnConstruction();

        private readonly Google.Protobuf.Collections.RepeatedField<TAuctionShopHistoryElement> elems_ = new Google.Protobuf.Collections.RepeatedField<TAuctionShopHistoryElement>();
        public Google.Protobuf.Collections.RepeatedField<TAuctionShopHistoryElement> Elems { get { return elems_; } }

        public GCAuctionShopHistoryPacket Clone() { return new GCAuctionShopHistoryPacket(this); }

        public GCAuctionShopHistoryPacket(GCAuctionShopHistoryPacket other) : this()
        {
            elems_.Add(other.elems_);
        }

        public override bool Equals(object other) { return Equals(other as GCAuctionShopHistoryPacket); }
        
        public bool Equals(GCAuctionShopHistoryPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCAuctionShopHistoryPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
