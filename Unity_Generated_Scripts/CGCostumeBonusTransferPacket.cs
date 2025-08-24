// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGCostumeBonusTransferPacket : IMessage<CGCostumeBonusTransferPacket>
    {
        private static readonly MessageParser<CGCostumeBonusTransferPacket> _parser = new MessageParser<CGCostumeBonusTransferPacket>(() => new CGCostumeBonusTransferPacket());
        
        public static MessageParser<CGCostumeBonusTransferPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGCostumeBonusTransferPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint sub_header_;
        public uint SubHeader
        {
            get { return sub_header_; }
            set { sub_header_ = value; }
        }

        private uint pos_;
        public uint Pos
        {
            get { return pos_; }
            set { pos_ = value; }
        }

        private TItemPos item_cell_;
        public TItemPos ItemCell
        {
            get { return item_cell_; }
            set { item_cell_ = value; }
        }

        public CGCostumeBonusTransferPacket Clone() { return new CGCostumeBonusTransferPacket(this); }

        public CGCostumeBonusTransferPacket(CGCostumeBonusTransferPacket other) : this()
        {
            sub_header_ = other.sub_header_;
            pos_ = other.pos_;
            item_cell_ = other.item_cell_;
        }

        public override bool Equals(object other) { return Equals(other as CGCostumeBonusTransferPacket); }
        
        public bool Equals(CGCostumeBonusTransferPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGCostumeBonusTransferPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
