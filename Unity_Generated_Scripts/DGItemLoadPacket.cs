// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class DGItemLoadPacket : IMessage<DGItemLoadPacket>
    {
        private static readonly MessageParser<DGItemLoadPacket> _parser = new MessageParser<DGItemLoadPacket>(() => new DGItemLoadPacket());
        
        public static MessageParser<DGItemLoadPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public DGItemLoadPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint pid_;
        public uint Pid
        {
            get { return pid_; }
            set { pid_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<TItemData> items_ = new Google.Protobuf.Collections.RepeatedField<TItemData>();
        public Google.Protobuf.Collections.RepeatedField<TItemData> Items { get { return items_; } }

        public DGItemLoadPacket Clone() { return new DGItemLoadPacket(this); }

        public DGItemLoadPacket(DGItemLoadPacket other) : this()
        {
            pid_ = other.pid_;
            items_.Add(other.items_);
        }

        public override bool Equals(object other) { return Equals(other as DGItemLoadPacket); }
        
        public bool Equals(DGItemLoadPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(DGItemLoadPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
