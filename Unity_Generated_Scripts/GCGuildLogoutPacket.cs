// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCGuildLogoutPacket : IMessage<GCGuildLogoutPacket>
    {
        private static readonly MessageParser<GCGuildLogoutPacket> _parser = new MessageParser<GCGuildLogoutPacket>(() => new GCGuildLogoutPacket());
        
        public static MessageParser<GCGuildLogoutPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCGuildLogoutPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint pid_;
        public uint Pid
        {
            get { return pid_; }
            set { pid_ = value; }
        }

        public GCGuildLogoutPacket Clone() { return new GCGuildLogoutPacket(this); }

        public GCGuildLogoutPacket(GCGuildLogoutPacket other) : this()
        {
            pid_ = other.pid_;
        }

        public override bool Equals(object other) { return Equals(other as GCGuildLogoutPacket); }
        
        public bool Equals(GCGuildLogoutPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCGuildLogoutPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
