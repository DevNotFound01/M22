// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGAuctionInsertItemPacket : IMessage<CGAuctionInsertItemPacket>
    {
        private static readonly MessageParser<CGAuctionInsertItemPacket> _parser = new MessageParser<CGAuctionInsertItemPacket>(() => new CGAuctionInsertItemPacket());
        
        public static MessageParser<CGAuctionInsertItemPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGAuctionInsertItemPacket() { OnConstruction(); }

        partial void OnConstruction();

        private TItemPos cell_;
        public TItemPos Cell
        {
            get { return cell_; }
            set { cell_ = value; }
        }

        private TItemPos target_cell_;
        public TItemPos TargetCell
        {
            get { return target_cell_; }
            set { target_cell_ = value; }
        }

        private ulong price_;
        public ulong Price
        {
            get { return price_; }
            set { price_ = value; }
        }

        public CGAuctionInsertItemPacket Clone() { return new CGAuctionInsertItemPacket(this); }

        public CGAuctionInsertItemPacket(CGAuctionInsertItemPacket other) : this()
        {
            cell_ = other.cell_;
            target_cell_ = other.target_cell_;
            price_ = other.price_;
        }

        public override bool Equals(object other) { return Equals(other as CGAuctionInsertItemPacket); }
        
        public bool Equals(CGAuctionInsertItemPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGAuctionInsertItemPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
