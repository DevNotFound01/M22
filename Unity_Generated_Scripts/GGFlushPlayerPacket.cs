// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GGFlushPlayerPacket : IMessage<GGFlushPlayerPacket>
    {
        private static readonly MessageParser<GGFlushPlayerPacket> _parser = new MessageParser<GGFlushPlayerPacket>(() => new GGFlushPlayerPacket());
        
        public static MessageParser<GGFlushPlayerPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GGFlushPlayerPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint pid_;
        public uint Pid
        {
            get { return pid_; }
            set { pid_ = value; }
        }

        public GGFlushPlayerPacket Clone() { return new GGFlushPlayerPacket(this); }

        public GGFlushPlayerPacket(GGFlushPlayerPacket other) : this()
        {
            pid_ = other.pid_;
        }

        public override bool Equals(object other) { return Equals(other as GGFlushPlayerPacket); }
        
        public bool Equals(GGFlushPlayerPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GGFlushPlayerPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
