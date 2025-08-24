// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class DGSafeboxLoadPacket : IMessage<DGSafeboxLoadPacket>
    {
        private static readonly MessageParser<DGSafeboxLoadPacket> _parser = new MessageParser<DGSafeboxLoadPacket>(() => new DGSafeboxLoadPacket());
        
        public static MessageParser<DGSafeboxLoadPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public DGSafeboxLoadPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint account_id_;
        public uint AccountId
        {
            get { return account_id_; }
            set { account_id_ = value; }
        }

        private uint size_;
        public uint Size
        {
            get { return size_; }
            set { size_ = value; }
        }

        private long gold_;
        public long Gold
        {
            get { return gold_; }
            set { gold_ = value; }
        }

        private bool is_mall_;
        public bool IsMall
        {
            get { return is_mall_; }
            set { is_mall_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<TItemData> items_ = new Google.Protobuf.Collections.RepeatedField<TItemData>();
        public Google.Protobuf.Collections.RepeatedField<TItemData> Items { get { return items_; } }

        public DGSafeboxLoadPacket Clone() { return new DGSafeboxLoadPacket(this); }

        public DGSafeboxLoadPacket(DGSafeboxLoadPacket other) : this()
        {
            account_id_ = other.account_id_;
            size_ = other.size_;
            gold_ = other.gold_;
            is_mall_ = other.is_mall_;
            items_.Add(other.items_);
        }

        public override bool Equals(object other) { return Equals(other as DGSafeboxLoadPacket); }
        
        public bool Equals(DGSafeboxLoadPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(DGSafeboxLoadPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
