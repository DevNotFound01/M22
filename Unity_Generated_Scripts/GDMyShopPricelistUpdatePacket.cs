// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GDMyShopPricelistUpdatePacket : IMessage<GDMyShopPricelistUpdatePacket>
    {
        private static readonly MessageParser<GDMyShopPricelistUpdatePacket> _parser = new MessageParser<GDMyShopPricelistUpdatePacket>(() => new GDMyShopPricelistUpdatePacket());
        
        public static MessageParser<GDMyShopPricelistUpdatePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GDMyShopPricelistUpdatePacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint owner_id_;
        public uint OwnerId
        {
            get { return owner_id_; }
            set { owner_id_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<TItemPriceInfo> price_info_ = new Google.Protobuf.Collections.RepeatedField<TItemPriceInfo>();
        public Google.Protobuf.Collections.RepeatedField<TItemPriceInfo> PriceInfo { get { return price_info_; } }

        public GDMyShopPricelistUpdatePacket Clone() { return new GDMyShopPricelistUpdatePacket(this); }

        public GDMyShopPricelistUpdatePacket(GDMyShopPricelistUpdatePacket other) : this()
        {
            owner_id_ = other.owner_id_;
            price_info_.Add(other.price_info_);
        }

        public override bool Equals(object other) { return Equals(other as GDMyShopPricelistUpdatePacket); }
        
        public bool Equals(GDMyShopPricelistUpdatePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GDMyShopPricelistUpdatePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
