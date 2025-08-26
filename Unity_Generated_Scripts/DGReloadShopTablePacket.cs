// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class DGReloadShopTablePacket : IMessage<DGReloadShopTablePacket>
    {
        private static readonly MessageParser<DGReloadShopTablePacket> _parser = new MessageParser<DGReloadShopTablePacket>(() => new DGReloadShopTablePacket());
        
        public static MessageParser<DGReloadShopTablePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public DGReloadShopTablePacket() { OnConstruction(); }

        partial void OnConstruction();

        private readonly Google.Protobuf.Collections.RepeatedField<TShopTable> shops_ = new Google.Protobuf.Collections.RepeatedField<TShopTable>();
        public Google.Protobuf.Collections.RepeatedField<TShopTable> Shops { get { return shops_; } }

        public DGReloadShopTablePacket Clone() { return new DGReloadShopTablePacket(this); }

        public DGReloadShopTablePacket(DGReloadShopTablePacket other) : this()
        {
            shops_.Add(other.shops_);
        }

        public override bool Equals(object other) { return Equals(other as DGReloadShopTablePacket); }
        
        public bool Equals(DGReloadShopTablePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(DGReloadShopTablePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
