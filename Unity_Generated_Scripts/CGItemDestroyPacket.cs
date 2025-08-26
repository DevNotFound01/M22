// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGItemDestroyPacket : IMessage<CGItemDestroyPacket>
    {
        private static readonly MessageParser<CGItemDestroyPacket> _parser = new MessageParser<CGItemDestroyPacket>(() => new CGItemDestroyPacket());
        
        public static MessageParser<CGItemDestroyPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGItemDestroyPacket() { OnConstruction(); }

        partial void OnConstruction();

        private TItemPos cell_;
        public TItemPos Cell
        {
            get { return cell_; }
            set { cell_ = value; }
        }

        private uint num_;
        public uint Num
        {
            get { return num_; }
            set { num_ = value; }
        }

        public CGItemDestroyPacket Clone() { return new CGItemDestroyPacket(this); }

        public CGItemDestroyPacket(CGItemDestroyPacket other) : this()
        {
            cell_ = other.cell_;
            num_ = other.num_;
        }

        public override bool Equals(object other) { return Equals(other as CGItemDestroyPacket); }
        
        public bool Equals(CGItemDestroyPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGItemDestroyPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
