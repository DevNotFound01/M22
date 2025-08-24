// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGCrystalRefinePacket : IMessage<CGCrystalRefinePacket>
    {
        private static readonly MessageParser<CGCrystalRefinePacket> _parser = new MessageParser<CGCrystalRefinePacket>(() => new CGCrystalRefinePacket());
        
        public static MessageParser<CGCrystalRefinePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGCrystalRefinePacket() { OnConstruction(); }

        partial void OnConstruction();

        private TItemPos crystal_cell_;
        public TItemPos CrystalCell
        {
            get { return crystal_cell_; }
            set { crystal_cell_ = value; }
        }

        private TItemPos scroll_cell_;
        public TItemPos ScrollCell
        {
            get { return scroll_cell_; }
            set { scroll_cell_ = value; }
        }

        public CGCrystalRefinePacket Clone() { return new CGCrystalRefinePacket(this); }

        public CGCrystalRefinePacket(CGCrystalRefinePacket other) : this()
        {
            crystal_cell_ = other.crystal_cell_;
            scroll_cell_ = other.scroll_cell_;
        }

        public override bool Equals(object other) { return Equals(other as CGCrystalRefinePacket); }
        
        public bool Equals(CGCrystalRefinePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGCrystalRefinePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
