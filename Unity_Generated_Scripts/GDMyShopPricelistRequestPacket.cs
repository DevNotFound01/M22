// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GDMyShopPricelistRequestPacket : IMessage<GDMyShopPricelistRequestPacket>
    {
        private static readonly MessageParser<GDMyShopPricelistRequestPacket> _parser = new MessageParser<GDMyShopPricelistRequestPacket>(() => new GDMyShopPricelistRequestPacket());
        
        public static MessageParser<GDMyShopPricelistRequestPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GDMyShopPricelistRequestPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint pid_;
        public uint Pid
        {
            get { return pid_; }
            set { pid_ = value; }
        }

        public GDMyShopPricelistRequestPacket Clone() { return new GDMyShopPricelistRequestPacket(this); }

        public GDMyShopPricelistRequestPacket(GDMyShopPricelistRequestPacket other) : this()
        {
            pid_ = other.pid_;
        }

        public override bool Equals(object other) { return Equals(other as GDMyShopPricelistRequestPacket); }
        
        public bool Equals(GDMyShopPricelistRequestPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GDMyShopPricelistRequestPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
