// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCSafeboxMoneyChangePacket : IMessage<GCSafeboxMoneyChangePacket>
    {
        private static readonly MessageParser<GCSafeboxMoneyChangePacket> _parser = new MessageParser<GCSafeboxMoneyChangePacket>(() => new GCSafeboxMoneyChangePacket());
        
        public static MessageParser<GCSafeboxMoneyChangePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCSafeboxMoneyChangePacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint money_;
        public uint Money
        {
            get { return money_; }
            set { money_ = value; }
        }

        public GCSafeboxMoneyChangePacket Clone() { return new GCSafeboxMoneyChangePacket(this); }

        public GCSafeboxMoneyChangePacket(GCSafeboxMoneyChangePacket other) : this()
        {
            money_ = other.money_;
        }

        public override bool Equals(object other) { return Equals(other as GCSafeboxMoneyChangePacket); }
        
        public bool Equals(GCSafeboxMoneyChangePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCSafeboxMoneyChangePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
