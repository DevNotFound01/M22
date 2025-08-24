// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGGuildOfferExpPacket : IMessage<CGGuildOfferExpPacket>
    {
        private static readonly MessageParser<CGGuildOfferExpPacket> _parser = new MessageParser<CGGuildOfferExpPacket>(() => new CGGuildOfferExpPacket());
        
        public static MessageParser<CGGuildOfferExpPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGGuildOfferExpPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint exp_;
        public uint Exp
        {
            get { return exp_; }
            set { exp_ = value; }
        }

        public CGGuildOfferExpPacket Clone() { return new CGGuildOfferExpPacket(this); }

        public CGGuildOfferExpPacket(CGGuildOfferExpPacket other) : this()
        {
            exp_ = other.exp_;
        }

        public override bool Equals(object other) { return Equals(other as CGGuildOfferExpPacket); }
        
        public bool Equals(CGGuildOfferExpPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGGuildOfferExpPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
