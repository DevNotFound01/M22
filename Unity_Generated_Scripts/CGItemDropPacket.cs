// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGItemDropPacket : IMessage<CGItemDropPacket>
    {
        private static readonly MessageParser<CGItemDropPacket> _parser = new MessageParser<CGItemDropPacket>(() => new CGItemDropPacket());
        
        public static MessageParser<CGItemDropPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGItemDropPacket() { OnConstruction(); }

        partial void OnConstruction();

        private TItemPos cell_;
        public TItemPos Cell
        {
            get { return cell_; }
            set { cell_ = value; }
        }

        private uint gold_;
        public uint Gold
        {
            get { return gold_; }
            set { gold_ = value; }
        }

        private uint count_;
        public uint Count
        {
            get { return count_; }
            set { count_ = value; }
        }

        public CGItemDropPacket Clone() { return new CGItemDropPacket(this); }

        public CGItemDropPacket(CGItemDropPacket other) : this()
        {
            cell_ = other.cell_;
            gold_ = other.gold_;
            count_ = other.count_;
        }

        public override bool Equals(object other) { return Equals(other as CGItemDropPacket); }
        
        public bool Equals(CGItemDropPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGItemDropPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
