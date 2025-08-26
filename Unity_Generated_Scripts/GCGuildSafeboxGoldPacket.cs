// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCGuildSafeboxGoldPacket : IMessage<GCGuildSafeboxGoldPacket>
    {
        private static readonly MessageParser<GCGuildSafeboxGoldPacket> _parser = new MessageParser<GCGuildSafeboxGoldPacket>(() => new GCGuildSafeboxGoldPacket());
        
        public static MessageParser<GCGuildSafeboxGoldPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCGuildSafeboxGoldPacket() { OnConstruction(); }

        partial void OnConstruction();

        private ulong gold_;
        public ulong Gold
        {
            get { return gold_; }
            set { gold_ = value; }
        }

        public GCGuildSafeboxGoldPacket Clone() { return new GCGuildSafeboxGoldPacket(this); }

        public GCGuildSafeboxGoldPacket(GCGuildSafeboxGoldPacket other) : this()
        {
            gold_ = other.gold_;
        }

        public override bool Equals(object other) { return Equals(other as GCGuildSafeboxGoldPacket); }
        
        public bool Equals(GCGuildSafeboxGoldPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCGuildSafeboxGoldPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
