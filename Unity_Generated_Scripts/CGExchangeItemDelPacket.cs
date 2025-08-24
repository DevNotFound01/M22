// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGExchangeItemDelPacket : IMessage<CGExchangeItemDelPacket>
    {
        private static readonly MessageParser<CGExchangeItemDelPacket> _parser = new MessageParser<CGExchangeItemDelPacket>(() => new CGExchangeItemDelPacket());
        
        public static MessageParser<CGExchangeItemDelPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGExchangeItemDelPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint display_pos_;
        public uint DisplayPos
        {
            get { return display_pos_; }
            set { display_pos_ = value; }
        }

        public CGExchangeItemDelPacket Clone() { return new CGExchangeItemDelPacket(this); }

        public CGExchangeItemDelPacket(CGExchangeItemDelPacket other) : this()
        {
            display_pos_ = other.display_pos_;
        }

        public override bool Equals(object other) { return Equals(other as CGExchangeItemDelPacket); }
        
        public bool Equals(CGExchangeItemDelPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGExchangeItemDelPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
