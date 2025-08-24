// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGRefinePacket : IMessage<CGRefinePacket>
    {
        private static readonly MessageParser<CGRefinePacket> _parser = new MessageParser<CGRefinePacket>(() => new CGRefinePacket());
        
        public static MessageParser<CGRefinePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGRefinePacket() { OnConstruction(); }

        partial void OnConstruction();

        private TItemPos cell_;
        public TItemPos Cell
        {
            get { return cell_; }
            set { cell_ = value; }
        }

        private uint type_;
        public uint Type
        {
            get { return type_; }
            set { type_ = value; }
        }

        private bool fast_refine_;
        public bool FastRefine
        {
            get { return fast_refine_; }
            set { fast_refine_ = value; }
        }

        public CGRefinePacket Clone() { return new CGRefinePacket(this); }

        public CGRefinePacket(CGRefinePacket other) : this()
        {
            cell_ = other.cell_;
            type_ = other.type_;
            fast_refine_ = other.fast_refine_;
        }

        public override bool Equals(object other) { return Equals(other as CGRefinePacket); }
        
        public bool Equals(CGRefinePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGRefinePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
