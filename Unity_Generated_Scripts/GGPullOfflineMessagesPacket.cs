// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GGPullOfflineMessagesPacket : IMessage<GGPullOfflineMessagesPacket>
    {
        private static readonly MessageParser<GGPullOfflineMessagesPacket> _parser = new MessageParser<GGPullOfflineMessagesPacket>(() => new GGPullOfflineMessagesPacket());
        
        public static MessageParser<GGPullOfflineMessagesPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GGPullOfflineMessagesPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint pid_;
        public uint Pid
        {
            get { return pid_; }
            set { pid_ = value; }
        }

        public GGPullOfflineMessagesPacket Clone() { return new GGPullOfflineMessagesPacket(this); }

        public GGPullOfflineMessagesPacket(GGPullOfflineMessagesPacket other) : this()
        {
            pid_ = other.pid_;
        }

        public override bool Equals(object other) { return Equals(other as GGPullOfflineMessagesPacket); }
        
        public bool Equals(GGPullOfflineMessagesPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GGPullOfflineMessagesPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
