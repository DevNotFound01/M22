// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGGuildSafeboxGiveGoldPacket : IMessage<CGGuildSafeboxGiveGoldPacket>
    {
        private static readonly MessageParser<CGGuildSafeboxGiveGoldPacket> _parser = new MessageParser<CGGuildSafeboxGiveGoldPacket>(() => new CGGuildSafeboxGiveGoldPacket());
        
        public static MessageParser<CGGuildSafeboxGiveGoldPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGGuildSafeboxGiveGoldPacket() { OnConstruction(); }

        partial void OnConstruction();

        private ulong gold_;
        public ulong Gold
        {
            get { return gold_; }
            set { gold_ = value; }
        }

        public CGGuildSafeboxGiveGoldPacket Clone() { return new CGGuildSafeboxGiveGoldPacket(this); }

        public CGGuildSafeboxGiveGoldPacket(CGGuildSafeboxGiveGoldPacket other) : this()
        {
            gold_ = other.gold_;
        }

        public override bool Equals(object other) { return Equals(other as CGGuildSafeboxGiveGoldPacket); }
        
        public bool Equals(CGGuildSafeboxGiveGoldPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGGuildSafeboxGiveGoldPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
