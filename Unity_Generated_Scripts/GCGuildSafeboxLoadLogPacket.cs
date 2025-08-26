// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCGuildSafeboxLoadLogPacket : IMessage<GCGuildSafeboxLoadLogPacket>
    {
        private static readonly MessageParser<GCGuildSafeboxLoadLogPacket> _parser = new MessageParser<GCGuildSafeboxLoadLogPacket>(() => new GCGuildSafeboxLoadLogPacket());
        
        public static MessageParser<GCGuildSafeboxLoadLogPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCGuildSafeboxLoadLogPacket() { OnConstruction(); }

        partial void OnConstruction();

        private readonly Google.Protobuf.Collections.RepeatedField<TGuildSafeboxLogTable> logs_ = new Google.Protobuf.Collections.RepeatedField<TGuildSafeboxLogTable>();
        public Google.Protobuf.Collections.RepeatedField<TGuildSafeboxLogTable> Logs { get { return logs_; } }

        public GCGuildSafeboxLoadLogPacket Clone() { return new GCGuildSafeboxLoadLogPacket(this); }

        public GCGuildSafeboxLoadLogPacket(GCGuildSafeboxLoadLogPacket other) : this()
        {
            logs_.Add(other.logs_);
        }

        public override bool Equals(object other) { return Equals(other as GCGuildSafeboxLoadLogPacket); }
        
        public bool Equals(GCGuildSafeboxLoadLogPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCGuildSafeboxLoadLogPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
