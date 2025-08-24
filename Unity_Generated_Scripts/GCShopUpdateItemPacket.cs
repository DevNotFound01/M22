// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCShopUpdateItemPacket : IMessage<GCShopUpdateItemPacket>
    {
        private static readonly MessageParser<GCShopUpdateItemPacket> _parser = new MessageParser<GCShopUpdateItemPacket>(() => new GCShopUpdateItemPacket());
        
        public static MessageParser<GCShopUpdateItemPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCShopUpdateItemPacket() { OnConstruction(); }

        partial void OnConstruction();

        private TShopItemTable item_;
        public TShopItemTable Item
        {
            get { return item_; }
            set { item_ = value; }
        }

        public GCShopUpdateItemPacket Clone() { return new GCShopUpdateItemPacket(this); }

        public GCShopUpdateItemPacket(GCShopUpdateItemPacket other) : this()
        {
            item_ = other.item_;
        }

        public override bool Equals(object other) { return Equals(other as GCShopUpdateItemPacket); }
        
        public bool Equals(GCShopUpdateItemPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCShopUpdateItemPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
