// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGShopBuyPacket : IMessage<CGShopBuyPacket>
    {
        private static readonly MessageParser<CGShopBuyPacket> _parser = new MessageParser<CGShopBuyPacket>(() => new CGShopBuyPacket());
        
        public static MessageParser<CGShopBuyPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGShopBuyPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint pos_;
        public uint Pos
        {
            get { return pos_; }
            set { pos_ = value; }
        }

        public CGShopBuyPacket Clone() { return new CGShopBuyPacket(this); }

        public CGShopBuyPacket(CGShopBuyPacket other) : this()
        {
            pos_ = other.pos_;
        }

        public override bool Equals(object other) { return Equals(other as CGShopBuyPacket); }
        
        public bool Equals(CGShopBuyPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGShopBuyPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
