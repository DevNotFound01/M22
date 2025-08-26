// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCAuctionShopTimeoutPacket : IMessage<GCAuctionShopTimeoutPacket>
    {
        private static readonly MessageParser<GCAuctionShopTimeoutPacket> _parser = new MessageParser<GCAuctionShopTimeoutPacket>(() => new GCAuctionShopTimeoutPacket());
        
        public static MessageParser<GCAuctionShopTimeoutPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCAuctionShopTimeoutPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint timeout_;
        public uint Timeout
        {
            get { return timeout_; }
            set { timeout_ = value; }
        }

        public GCAuctionShopTimeoutPacket Clone() { return new GCAuctionShopTimeoutPacket(this); }

        public GCAuctionShopTimeoutPacket(GCAuctionShopTimeoutPacket other) : this()
        {
            timeout_ = other.timeout_;
        }

        public override bool Equals(object other) { return Equals(other as GCAuctionShopTimeoutPacket); }
        
        public bool Equals(GCAuctionShopTimeoutPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCAuctionShopTimeoutPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
