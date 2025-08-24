// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCGuildWarEndListPacket : IMessage<GCGuildWarEndListPacket>
    {
        private static readonly MessageParser<GCGuildWarEndListPacket> _parser = new MessageParser<GCGuildWarEndListPacket>(() => new GCGuildWarEndListPacket());
        
        public static MessageParser<GCGuildWarEndListPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCGuildWarEndListPacket() { OnConstruction(); }

        partial void OnConstruction();

        private WarInfo wars_;
        public WarInfo Wars
        {
            get { return wars_; }
            set { wars_ = value; }
        }

        public GCGuildWarEndListPacket Clone() { return new GCGuildWarEndListPacket(this); }

        public GCGuildWarEndListPacket(GCGuildWarEndListPacket other) : this()
        {
            wars_ = other.wars_;
        }

        public override bool Equals(object other) { return Equals(other as GCGuildWarEndListPacket); }
        
        public bool Equals(GCGuildWarEndListPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCGuildWarEndListPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
