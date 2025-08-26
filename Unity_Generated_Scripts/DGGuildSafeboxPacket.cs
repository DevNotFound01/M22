// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class DGGuildSafeboxPacket : IMessage<DGGuildSafeboxPacket>
    {
        private static readonly MessageParser<DGGuildSafeboxPacket> _parser = new MessageParser<DGGuildSafeboxPacket>(() => new DGGuildSafeboxPacket());
        
        public static MessageParser<DGGuildSafeboxPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public DGGuildSafeboxPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint sub_header_;
        public uint SubHeader
        {
            get { return sub_header_; }
            set { sub_header_ = value; }
        }

        private uint guild_id_;
        public uint GuildId
        {
            get { return guild_id_; }
            set { guild_id_ = value; }
        }

        private TItemData item_;
        public TItemData Item
        {
            get { return item_; }
            set { item_ = value; }
        }

        private ulong gold_;
        public ulong Gold
        {
            get { return gold_; }
            set { gold_ = value; }
        }

        private uint size_;
        public uint Size
        {
            get { return size_; }
            set { size_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<TItemData> items_ = new Google.Protobuf.Collections.RepeatedField<TItemData>();
        public Google.Protobuf.Collections.RepeatedField<TItemData> Items { get { return items_; } }

        private TGuildSafeboxLogTable added_log_;
        public TGuildSafeboxLogTable AddedLog
        {
            get { return added_log_; }
            set { added_log_ = value; }
        }

        public DGGuildSafeboxPacket Clone() { return new DGGuildSafeboxPacket(this); }

        public DGGuildSafeboxPacket(DGGuildSafeboxPacket other) : this()
        {
            sub_header_ = other.sub_header_;
            guild_id_ = other.guild_id_;
            item_ = other.item_;
            gold_ = other.gold_;
            size_ = other.size_;
            items_.Add(other.items_);
            added_log_ = other.added_log_;
        }

        public override bool Equals(object other) { return Equals(other as DGGuildSafeboxPacket); }
        
        public bool Equals(DGGuildSafeboxPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(DGGuildSafeboxPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
