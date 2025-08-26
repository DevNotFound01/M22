// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class DGOfflineMessagesLoadPacket : IMessage<DGOfflineMessagesLoadPacket>
    {
        private static readonly MessageParser<DGOfflineMessagesLoadPacket> _parser = new MessageParser<DGOfflineMessagesLoadPacket>(() => new DGOfflineMessagesLoadPacket());
        
        public static MessageParser<DGOfflineMessagesLoadPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public DGOfflineMessagesLoadPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint pid_;
        public uint Pid
        {
            get { return pid_; }
            set { pid_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<TOfflineMessage> messages_ = new Google.Protobuf.Collections.RepeatedField<TOfflineMessage>();
        public Google.Protobuf.Collections.RepeatedField<TOfflineMessage> Messages { get { return messages_; } }

        public DGOfflineMessagesLoadPacket Clone() { return new DGOfflineMessagesLoadPacket(this); }

        public DGOfflineMessagesLoadPacket(DGOfflineMessagesLoadPacket other) : this()
        {
            pid_ = other.pid_;
            messages_.Add(other.messages_);
        }

        public override bool Equals(object other) { return Equals(other as DGOfflineMessagesLoadPacket); }
        
        public bool Equals(DGOfflineMessagesLoadPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(DGOfflineMessagesLoadPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
