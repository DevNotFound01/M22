// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCGuildSafeboxOpenPacket : IMessage<GCGuildSafeboxOpenPacket>
    {
        private static readonly MessageParser<GCGuildSafeboxOpenPacket> _parser = new MessageParser<GCGuildSafeboxOpenPacket>(() => new GCGuildSafeboxOpenPacket());
        
        public static MessageParser<GCGuildSafeboxOpenPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCGuildSafeboxOpenPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint size_;
        public uint Size
        {
            get { return size_; }
            set { size_ = value; }
        }

        public GCGuildSafeboxOpenPacket Clone() { return new GCGuildSafeboxOpenPacket(this); }

        public GCGuildSafeboxOpenPacket(GCGuildSafeboxOpenPacket other) : this()
        {
            size_ = other.size_;
        }

        public override bool Equals(object other) { return Equals(other as GCGuildSafeboxOpenPacket); }
        
        public bool Equals(GCGuildSafeboxOpenPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCGuildSafeboxOpenPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
