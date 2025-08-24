// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCGuildMoneyChangePacket : IMessage<GCGuildMoneyChangePacket>
    {
        private static readonly MessageParser<GCGuildMoneyChangePacket> _parser = new MessageParser<GCGuildMoneyChangePacket>(() => new GCGuildMoneyChangePacket());
        
        public static MessageParser<GCGuildMoneyChangePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCGuildMoneyChangePacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint gold_;
        public uint Gold
        {
            get { return gold_; }
            set { gold_ = value; }
        }

        public GCGuildMoneyChangePacket Clone() { return new GCGuildMoneyChangePacket(this); }

        public GCGuildMoneyChangePacket(GCGuildMoneyChangePacket other) : this()
        {
            gold_ = other.gold_;
        }

        public override bool Equals(object other) { return Equals(other as GCGuildMoneyChangePacket); }
        
        public bool Equals(GCGuildMoneyChangePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCGuildMoneyChangePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
