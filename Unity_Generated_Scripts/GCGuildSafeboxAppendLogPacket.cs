// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCGuildSafeboxAppendLogPacket : IMessage<GCGuildSafeboxAppendLogPacket>
    {
        private static readonly MessageParser<GCGuildSafeboxAppendLogPacket> _parser = new MessageParser<GCGuildSafeboxAppendLogPacket>(() => new GCGuildSafeboxAppendLogPacket());
        
        public static MessageParser<GCGuildSafeboxAppendLogPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCGuildSafeboxAppendLogPacket() { OnConstruction(); }

        partial void OnConstruction();

        private TGuildSafeboxLogTable log_;
        public TGuildSafeboxLogTable Log
        {
            get { return log_; }
            set { log_ = value; }
        }

        public GCGuildSafeboxAppendLogPacket Clone() { return new GCGuildSafeboxAppendLogPacket(this); }

        public GCGuildSafeboxAppendLogPacket(GCGuildSafeboxAppendLogPacket other) : this()
        {
            log_ = other.log_;
        }

        public override bool Equals(object other) { return Equals(other as GCGuildSafeboxAppendLogPacket); }
        
        public bool Equals(GCGuildSafeboxAppendLogPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCGuildSafeboxAppendLogPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
