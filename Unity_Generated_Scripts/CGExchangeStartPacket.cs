// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGExchangeStartPacket : IMessage<CGExchangeStartPacket>
    {
        private static readonly MessageParser<CGExchangeStartPacket> _parser = new MessageParser<CGExchangeStartPacket>(() => new CGExchangeStartPacket());
        
        public static MessageParser<CGExchangeStartPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGExchangeStartPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint other_vid_;
        public uint OtherVid
        {
            get { return other_vid_; }
            set { other_vid_ = value; }
        }

        public CGExchangeStartPacket Clone() { return new CGExchangeStartPacket(this); }

        public CGExchangeStartPacket(CGExchangeStartPacket other) : this()
        {
            other_vid_ = other.other_vid_;
        }

        public override bool Equals(object other) { return Equals(other as CGExchangeStartPacket); }
        
        public bool Equals(CGExchangeStartPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGExchangeStartPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
