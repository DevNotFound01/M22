// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GGGiveGoldPacket : IMessage<GGGiveGoldPacket>
    {
        private static readonly MessageParser<GGGiveGoldPacket> _parser = new MessageParser<GGGiveGoldPacket>(() => new GGGiveGoldPacket());
        
        public static MessageParser<GGGiveGoldPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GGGiveGoldPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint pid_;
        public uint Pid
        {
            get { return pid_; }
            set { pid_ = value; }
        }

        private long gold_;
        public long Gold
        {
            get { return gold_; }
            set { gold_ = value; }
        }

        public GGGiveGoldPacket Clone() { return new GGGiveGoldPacket(this); }

        public GGGiveGoldPacket(GGGiveGoldPacket other) : this()
        {
            pid_ = other.pid_;
            gold_ = other.gold_;
        }

        public override bool Equals(object other) { return Equals(other as GGGiveGoldPacket); }
        
        public bool Equals(GGGiveGoldPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GGGiveGoldPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
