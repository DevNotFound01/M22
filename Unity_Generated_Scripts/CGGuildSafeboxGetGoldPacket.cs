// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGGuildSafeboxGetGoldPacket : IMessage<CGGuildSafeboxGetGoldPacket>
    {
        private static readonly MessageParser<CGGuildSafeboxGetGoldPacket> _parser = new MessageParser<CGGuildSafeboxGetGoldPacket>(() => new CGGuildSafeboxGetGoldPacket());
        
        public static MessageParser<CGGuildSafeboxGetGoldPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGGuildSafeboxGetGoldPacket() { OnConstruction(); }

        partial void OnConstruction();

        private ulong gold_;
        public ulong Gold
        {
            get { return gold_; }
            set { gold_ = value; }
        }

        public CGGuildSafeboxGetGoldPacket Clone() { return new CGGuildSafeboxGetGoldPacket(this); }

        public CGGuildSafeboxGetGoldPacket(CGGuildSafeboxGetGoldPacket other) : this()
        {
            gold_ = other.gold_;
        }

        public override bool Equals(object other) { return Equals(other as CGGuildSafeboxGetGoldPacket); }
        
        public bool Equals(CGGuildSafeboxGetGoldPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGGuildSafeboxGetGoldPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
