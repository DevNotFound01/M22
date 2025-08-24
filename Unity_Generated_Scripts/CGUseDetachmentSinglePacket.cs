// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGUseDetachmentSinglePacket : IMessage<CGUseDetachmentSinglePacket>
    {
        private static readonly MessageParser<CGUseDetachmentSinglePacket> _parser = new MessageParser<CGUseDetachmentSinglePacket>(() => new CGUseDetachmentSinglePacket());
        
        public static MessageParser<CGUseDetachmentSinglePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGUseDetachmentSinglePacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint cell_detachment_;
        public uint CellDetachment
        {
            get { return cell_detachment_; }
            set { cell_detachment_ = value; }
        }

        private uint cell_item_;
        public uint CellItem
        {
            get { return cell_item_; }
            set { cell_item_ = value; }
        }

        private uint slot_index_;
        public uint SlotIndex
        {
            get { return slot_index_; }
            set { slot_index_ = value; }
        }

        public CGUseDetachmentSinglePacket Clone() { return new CGUseDetachmentSinglePacket(this); }

        public CGUseDetachmentSinglePacket(CGUseDetachmentSinglePacket other) : this()
        {
            cell_detachment_ = other.cell_detachment_;
            cell_item_ = other.cell_item_;
            slot_index_ = other.slot_index_;
        }

        public override bool Equals(object other) { return Equals(other as CGUseDetachmentSinglePacket); }
        
        public bool Equals(CGUseDetachmentSinglePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGUseDetachmentSinglePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
