// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCAuctionShopPacket : IMessage<GCAuctionShopPacket>
    {
        private static readonly MessageParser<GCAuctionShopPacket> _parser = new MessageParser<GCAuctionShopPacket>(() => new GCAuctionShopPacket());
        
        public static MessageParser<GCAuctionShopPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCAuctionShopPacket() { OnConstruction(); }

        partial void OnConstruction();

        private string name_;
        public string Name
        {
            get { return name_; }
            set { name_ = value; }
        }

        private uint timeout_;
        public uint Timeout
        {
            get { return timeout_; }
            set { timeout_ = value; }
        }

        private ulong gold_;
        public ulong Gold
        {
            get { return gold_; }
            set { gold_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<TItemData> items_ = new Google.Protobuf.Collections.RepeatedField<TItemData>();
        public Google.Protobuf.Collections.RepeatedField<TItemData> Items { get { return items_; } }

        public GCAuctionShopPacket Clone() { return new GCAuctionShopPacket(this); }

        public GCAuctionShopPacket(GCAuctionShopPacket other) : this()
        {
            name_ = other.name_;
            timeout_ = other.timeout_;
            gold_ = other.gold_;
            items_.Add(other.items_);
        }

        public override bool Equals(object other) { return Equals(other as GCAuctionShopPacket); }
        
        public bool Equals(GCAuctionShopPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCAuctionShopPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
