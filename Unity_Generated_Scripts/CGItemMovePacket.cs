// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGItemMovePacket : IMessage<CGItemMovePacket>
    {
        private static readonly MessageParser<CGItemMovePacket> _parser = new MessageParser<CGItemMovePacket>(() => new CGItemMovePacket());
        
        public static MessageParser<CGItemMovePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGItemMovePacket() { OnConstruction(); }

        partial void OnConstruction();

        private TItemPos cell_;
        public TItemPos Cell
        {
            get { return cell_; }
            set { cell_ = value; }
        }

        private TItemPos cell_to_;
        public TItemPos CellTo
        {
            get { return cell_to_; }
            set { cell_to_ = value; }
        }

        private uint count_;
        public uint Count
        {
            get { return count_; }
            set { count_ = value; }
        }

        public CGItemMovePacket Clone() { return new CGItemMovePacket(this); }

        public CGItemMovePacket(CGItemMovePacket other) : this()
        {
            cell_ = other.cell_;
            cell_to_ = other.cell_to_;
            count_ = other.count_;
        }

        public override bool Equals(object other) { return Equals(other as CGItemMovePacket); }
        
        public bool Equals(CGItemMovePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGItemMovePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
