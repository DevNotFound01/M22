// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGGuildChargeGSPPacket : IMessage<CGGuildChargeGSPPacket>
    {
        private static readonly MessageParser<CGGuildChargeGSPPacket> _parser = new MessageParser<CGGuildChargeGSPPacket>(() => new CGGuildChargeGSPPacket());
        
        public static MessageParser<CGGuildChargeGSPPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGGuildChargeGSPPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint amount_;
        public uint Amount
        {
            get { return amount_; }
            set { amount_ = value; }
        }

        public CGGuildChargeGSPPacket Clone() { return new CGGuildChargeGSPPacket(this); }

        public CGGuildChargeGSPPacket(CGGuildChargeGSPPacket other) : this()
        {
            amount_ = other.amount_;
        }

        public override bool Equals(object other) { return Equals(other as CGGuildChargeGSPPacket); }
        
        public bool Equals(CGGuildChargeGSPPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGGuildChargeGSPPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
