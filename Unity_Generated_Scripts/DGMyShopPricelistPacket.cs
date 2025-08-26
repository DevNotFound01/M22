// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class DGMyShopPricelistPacket : IMessage<DGMyShopPricelistPacket>
    {
        private static readonly MessageParser<DGMyShopPricelistPacket> _parser = new MessageParser<DGMyShopPricelistPacket>(() => new DGMyShopPricelistPacket());
        
        public static MessageParser<DGMyShopPricelistPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public DGMyShopPricelistPacket() { OnConstruction(); }

        partial void OnConstruction();

        private readonly Google.Protobuf.Collections.RepeatedField<TItemPriceInfo> price_info_ = new Google.Protobuf.Collections.RepeatedField<TItemPriceInfo>();
        public Google.Protobuf.Collections.RepeatedField<TItemPriceInfo> PriceInfo { get { return price_info_; } }

        public DGMyShopPricelistPacket Clone() { return new DGMyShopPricelistPacket(this); }

        public DGMyShopPricelistPacket(DGMyShopPricelistPacket other) : this()
        {
            price_info_.Add(other.price_info_);
        }

        public override bool Equals(object other) { return Equals(other as DGMyShopPricelistPacket); }
        
        public bool Equals(DGMyShopPricelistPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(DGMyShopPricelistPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
