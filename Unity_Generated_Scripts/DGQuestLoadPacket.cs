// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class DGQuestLoadPacket : IMessage<DGQuestLoadPacket>
    {
        private static readonly MessageParser<DGQuestLoadPacket> _parser = new MessageParser<DGQuestLoadPacket>(() => new DGQuestLoadPacket());
        
        public static MessageParser<DGQuestLoadPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public DGQuestLoadPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint pid_;
        public uint Pid
        {
            get { return pid_; }
            set { pid_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<TQuestTable> quests_ = new Google.Protobuf.Collections.RepeatedField<TQuestTable>();
        public Google.Protobuf.Collections.RepeatedField<TQuestTable> Quests { get { return quests_; } }

        public DGQuestLoadPacket Clone() { return new DGQuestLoadPacket(this); }

        public DGQuestLoadPacket(DGQuestLoadPacket other) : this()
        {
            pid_ = other.pid_;
            quests_.Add(other.quests_);
        }

        public override bool Equals(object other) { return Equals(other as DGQuestLoadPacket); }
        
        public bool Equals(DGQuestLoadPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(DGQuestLoadPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
