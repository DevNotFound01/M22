// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGItemMultiUsePacket : IMessage<CGItemMultiUsePacket>
    {
        private static readonly MessageParser<CGItemMultiUsePacket> _parser = new MessageParser<CGItemMultiUsePacket>(() => new CGItemMultiUsePacket());
        
        public static MessageParser<CGItemMultiUsePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGItemMultiUsePacket() { OnConstruction(); }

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

        public CGItemMultiUsePacket Clone() { return new CGItemMultiUsePacket(this); }

        public CGItemMultiUsePacket(CGItemMultiUsePacket other) : this()
        {
            cell_ = other.cell_;
            count_ = other.count_;
        }

        public override bool Equals(object other) { return Equals(other as CGItemMultiUsePacket); }
        
        public bool Equals(CGItemMultiUsePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGItemMultiUsePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
