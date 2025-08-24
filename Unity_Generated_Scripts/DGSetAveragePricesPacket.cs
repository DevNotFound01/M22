// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class DGSetAveragePricesPacket : IMessage<DGSetAveragePricesPacket>
    {
        private static readonly MessageParser<DGSetAveragePricesPacket> _parser = new MessageParser<DGSetAveragePricesPacket>(() => new DGSetAveragePricesPacket());
        
        public static MessageParser<DGSetAveragePricesPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public DGSetAveragePricesPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint vnum_;
        public uint Vnum
        {
            get { return vnum_; }
            set { vnum_ = value; }
        }

        private ulong price_;
        public ulong Price
        {
            get { return price_; }
            set { price_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<Element> prices_ = new Google.Protobuf.Collections.RepeatedField<Element>();
        public Google.Protobuf.Collections.RepeatedField<Element> Prices { get { return prices_; } }

        public DGSetAveragePricesPacket Clone() { return new DGSetAveragePricesPacket(this); }

        public DGSetAveragePricesPacket(DGSetAveragePricesPacket other) : this()
        {
            vnum_ = other.vnum_;
            price_ = other.price_;
            prices_.Add(other.prices_);
        }

        public override bool Equals(object other) { return Equals(other as DGSetAveragePricesPacket); }
        
        public bool Equals(DGSetAveragePricesPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(DGSetAveragePricesPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
