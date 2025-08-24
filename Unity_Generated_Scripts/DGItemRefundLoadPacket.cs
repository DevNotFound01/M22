// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class DGItemRefundLoadPacket : IMessage<DGItemRefundLoadPacket>
    {
        private static readonly MessageParser<DGItemRefundLoadPacket> _parser = new MessageParser<DGItemRefundLoadPacket>(() => new DGItemRefundLoadPacket());
        
        public static MessageParser<DGItemRefundLoadPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public DGItemRefundLoadPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint id_;
        public uint Id
        {
            get { return id_; }
            set { id_ = value; }
        }

        private bool socket_set_;
        public bool SocketSet
        {
            get { return socket_set_; }
            set { socket_set_ = value; }
        }

        private TItemData item_;
        public TItemData Item
        {
            get { return item_; }
            set { item_ = value; }
        }

        private uint pid_;
        public uint Pid
        {
            get { return pid_; }
            set { pid_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<RefundItem> items_ = new Google.Protobuf.Collections.RepeatedField<RefundItem>();
        public Google.Protobuf.Collections.RepeatedField<RefundItem> Items { get { return items_; } }

        public DGItemRefundLoadPacket Clone() { return new DGItemRefundLoadPacket(this); }

        public DGItemRefundLoadPacket(DGItemRefundLoadPacket other) : this()
        {
            id_ = other.id_;
            socket_set_ = other.socket_set_;
            item_ = other.item_;
            pid_ = other.pid_;
            items_.Add(other.items_);
        }

        public override bool Equals(object other) { return Equals(other as DGItemRefundLoadPacket); }
        
        public bool Equals(DGItemRefundLoadPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(DGItemRefundLoadPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
