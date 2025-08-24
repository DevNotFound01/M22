// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGGiveItemPacket : IMessage<CGGiveItemPacket>
    {
        private static readonly MessageParser<CGGiveItemPacket> _parser = new MessageParser<CGGiveItemPacket>(() => new CGGiveItemPacket());
        
        public static MessageParser<CGGiveItemPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGGiveItemPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint target_vid_;
        public uint TargetVid
        {
            get { return target_vid_; }
            set { target_vid_ = value; }
        }

        private TItemPos cell_;
        public TItemPos Cell
        {
            get { return cell_; }
            set { cell_ = value; }
        }

        private uint item_count_;
        public uint ItemCount
        {
            get { return item_count_; }
            set { item_count_ = value; }
        }

        public CGGiveItemPacket Clone() { return new CGGiveItemPacket(this); }

        public CGGiveItemPacket(CGGiveItemPacket other) : this()
        {
            target_vid_ = other.target_vid_;
            cell_ = other.cell_;
            item_count_ = other.item_count_;
        }

        public override bool Equals(object other) { return Equals(other as CGGiveItemPacket); }
        
        public bool Equals(CGGiveItemPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGGiveItemPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
