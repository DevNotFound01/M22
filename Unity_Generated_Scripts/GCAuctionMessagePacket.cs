// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCAuctionMessagePacket : IMessage<GCAuctionMessagePacket>
    {
        private static readonly MessageParser<GCAuctionMessagePacket> _parser = new MessageParser<GCAuctionMessagePacket>(() => new GCAuctionMessagePacket());
        
        public static MessageParser<GCAuctionMessagePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCAuctionMessagePacket() { OnConstruction(); }

        partial void OnConstruction();

        private string message_;
        public string Message
        {
            get { return message_; }
            set { message_ = value; }
        }

        public GCAuctionMessagePacket Clone() { return new GCAuctionMessagePacket(this); }

        public GCAuctionMessagePacket(GCAuctionMessagePacket other) : this()
        {
            message_ = other.message_;
        }

        public override bool Equals(object other) { return Equals(other as GCAuctionMessagePacket); }
        
        public bool Equals(GCAuctionMessagePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCAuctionMessagePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
