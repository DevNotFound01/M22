// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCGuildChangeMemberGeneralPacket : IMessage<GCGuildChangeMemberGeneralPacket>
    {
        private static readonly MessageParser<GCGuildChangeMemberGeneralPacket> _parser = new MessageParser<GCGuildChangeMemberGeneralPacket>(() => new GCGuildChangeMemberGeneralPacket());
        
        public static MessageParser<GCGuildChangeMemberGeneralPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCGuildChangeMemberGeneralPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint pid_;
        public uint Pid
        {
            get { return pid_; }
            set { pid_ = value; }
        }

        private bool flag_;
        public bool Flag
        {
            get { return flag_; }
            set { flag_ = value; }
        }

        public GCGuildChangeMemberGeneralPacket Clone() { return new GCGuildChangeMemberGeneralPacket(this); }

        public GCGuildChangeMemberGeneralPacket(GCGuildChangeMemberGeneralPacket other) : this()
        {
            pid_ = other.pid_;
            flag_ = other.flag_;
        }

        public override bool Equals(object other) { return Equals(other as GCGuildChangeMemberGeneralPacket); }
        
        public bool Equals(GCGuildChangeMemberGeneralPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCGuildChangeMemberGeneralPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
