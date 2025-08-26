// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGAcceRefineCheckinPacket : IMessage<CGAcceRefineCheckinPacket>
    {
        private static readonly MessageParser<CGAcceRefineCheckinPacket> _parser = new MessageParser<CGAcceRefineCheckinPacket>(() => new CGAcceRefineCheckinPacket());
        
        public static MessageParser<CGAcceRefineCheckinPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGAcceRefineCheckinPacket() { OnConstruction(); }

        partial void OnConstruction();

        private TItemPos item_cell_;
        public TItemPos ItemCell
        {
            get { return item_cell_; }
            set { item_cell_ = value; }
        }

        private uint acce_pos_;
        public uint AccePos
        {
            get { return acce_pos_; }
            set { acce_pos_ = value; }
        }

        public CGAcceRefineCheckinPacket Clone() { return new CGAcceRefineCheckinPacket(this); }

        public CGAcceRefineCheckinPacket(CGAcceRefineCheckinPacket other) : this()
        {
            item_cell_ = other.item_cell_;
            acce_pos_ = other.acce_pos_;
        }

        public override bool Equals(object other) { return Equals(other as CGAcceRefineCheckinPacket); }
        
        public bool Equals(CGAcceRefineCheckinPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGAcceRefineCheckinPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
