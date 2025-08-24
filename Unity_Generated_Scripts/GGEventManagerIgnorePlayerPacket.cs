// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GGEventManagerIgnorePlayerPacket : IMessage<GGEventManagerIgnorePlayerPacket>
    {
        private static readonly MessageParser<GGEventManagerIgnorePlayerPacket> _parser = new MessageParser<GGEventManagerIgnorePlayerPacket>(() => new GGEventManagerIgnorePlayerPacket());
        
        public static MessageParser<GGEventManagerIgnorePlayerPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GGEventManagerIgnorePlayerPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint pid_;
        public uint Pid
        {
            get { return pid_; }
            set { pid_ = value; }
        }

        public GGEventManagerIgnorePlayerPacket Clone() { return new GGEventManagerIgnorePlayerPacket(this); }

        public GGEventManagerIgnorePlayerPacket(GGEventManagerIgnorePlayerPacket other) : this()
        {
            pid_ = other.pid_;
        }

        public override bool Equals(object other) { return Equals(other as GGEventManagerIgnorePlayerPacket); }
        
        public bool Equals(GGEventManagerIgnorePlayerPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GGEventManagerIgnorePlayerPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
