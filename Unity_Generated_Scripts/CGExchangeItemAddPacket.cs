// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGExchangeItemAddPacket : IMessage<CGExchangeItemAddPacket>
    {
        private static readonly MessageParser<CGExchangeItemAddPacket> _parser = new MessageParser<CGExchangeItemAddPacket>(() => new CGExchangeItemAddPacket());
        
        public static MessageParser<CGExchangeItemAddPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGExchangeItemAddPacket() { OnConstruction(); }

        partial void OnConstruction();

        private TItemPos cell_;
        public TItemPos Cell
        {
            get { return cell_; }
            set { cell_ = value; }
        }

        private uint display_pos_;
        public uint DisplayPos
        {
            get { return display_pos_; }
            set { display_pos_ = value; }
        }

        public CGExchangeItemAddPacket Clone() { return new CGExchangeItemAddPacket(this); }

        public CGExchangeItemAddPacket(CGExchangeItemAddPacket other) : this()
        {
            cell_ = other.cell_;
            display_pos_ = other.display_pos_;
        }

        public override bool Equals(object other) { return Equals(other as CGExchangeItemAddPacket); }
        
        public bool Equals(CGExchangeItemAddPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGExchangeItemAddPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
