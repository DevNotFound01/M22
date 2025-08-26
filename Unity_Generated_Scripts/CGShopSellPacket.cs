// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGShopSellPacket : IMessage<CGShopSellPacket>
    {
        private static readonly MessageParser<CGShopSellPacket> _parser = new MessageParser<CGShopSellPacket>(() => new CGShopSellPacket());
        
        public static MessageParser<CGShopSellPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGShopSellPacket() { OnConstruction(); }

        partial void OnConstruction();

        private TItemPos cell_;
        public TItemPos Cell
        {
            get { return cell_; }
            set { cell_ = value; }
        }

        private uint count_;
        public uint Count
        {
            get { return count_; }
            set { count_ = value; }
        }

        public CGShopSellPacket Clone() { return new CGShopSellPacket(this); }

        public CGShopSellPacket(CGShopSellPacket other) : this()
        {
            cell_ = other.cell_;
            count_ = other.count_;
        }

        public override bool Equals(object other) { return Equals(other as CGShopSellPacket); }
        
        public bool Equals(CGShopSellPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGShopSellPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
