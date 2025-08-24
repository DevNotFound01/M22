// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGItemUseToItemPacket : IMessage<CGItemUseToItemPacket>
    {
        private static readonly MessageParser<CGItemUseToItemPacket> _parser = new MessageParser<CGItemUseToItemPacket>(() => new CGItemUseToItemPacket());
        
        public static MessageParser<CGItemUseToItemPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGItemUseToItemPacket() { OnConstruction(); }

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

        public CGItemUseToItemPacket Clone() { return new CGItemUseToItemPacket(this); }

        public CGItemUseToItemPacket(CGItemUseToItemPacket other) : this()
        {
            cell_ = other.cell_;
            target_cell_ = other.target_cell_;
        }

        public override bool Equals(object other) { return Equals(other as CGItemUseToItemPacket); }
        
        public bool Equals(CGItemUseToItemPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGItemUseToItemPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
