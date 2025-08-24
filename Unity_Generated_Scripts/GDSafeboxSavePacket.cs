// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GDSafeboxSavePacket : IMessage<GDSafeboxSavePacket>
    {
        private static readonly MessageParser<GDSafeboxSavePacket> _parser = new MessageParser<GDSafeboxSavePacket>(() => new GDSafeboxSavePacket());
        
        public static MessageParser<GDSafeboxSavePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GDSafeboxSavePacket() { OnConstruction(); }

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

        private readonly Google.Protobuf.Collections.RepeatedField<TItemData> items_ = new Google.Protobuf.Collections.RepeatedField<TItemData>();
        public Google.Protobuf.Collections.RepeatedField<TItemData> Items { get { return items_; } }

        public GDSafeboxSavePacket Clone() { return new GDSafeboxSavePacket(this); }

        public GDSafeboxSavePacket(GDSafeboxSavePacket other) : this()
        {
            account_id_ = other.account_id_;
            size_ = other.size_;
            gold_ = other.gold_;
            items_.Add(other.items_);
        }

        public override bool Equals(object other) { return Equals(other as GDSafeboxSavePacket); }
        
        public bool Equals(GDSafeboxSavePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GDSafeboxSavePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
