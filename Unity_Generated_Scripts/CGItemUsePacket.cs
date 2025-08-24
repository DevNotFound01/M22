// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGItemUsePacket : IMessage<CGItemUsePacket>
    {
        private static readonly MessageParser<CGItemUsePacket> _parser = new MessageParser<CGItemUsePacket>(() => new CGItemUsePacket());
        
        public static MessageParser<CGItemUsePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGItemUsePacket() { OnConstruction(); }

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

        public CGItemUsePacket Clone() { return new CGItemUsePacket(this); }

        public CGItemUsePacket(CGItemUsePacket other) : this()
        {
            cell_ = other.cell_;
            count_ = other.count_;
        }

        public override bool Equals(object other) { return Equals(other as CGItemUsePacket); }
        
        public bool Equals(CGItemUsePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGItemUsePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
