// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class TGuildSafeboxLogTable : IMessage<TGuildSafeboxLogTable>
    {
        private static readonly MessageParser<TGuildSafeboxLogTable> _parser = new MessageParser<TGuildSafeboxLogTable>(() => new TGuildSafeboxLogTable());
        
        public static MessageParser<TGuildSafeboxLogTable> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public TGuildSafeboxLogTable() { OnConstruction(); }

        partial void OnConstruction();

        private uint type_;
        public uint Type
        {
            get { return type_; }
            set { type_ = value; }
        }

        private uint pid_;
        public uint Pid
        {
            get { return pid_; }
            set { pid_ = value; }
        }

        private Google.Protobuf.ByteString player_name_;
        public Google.Protobuf.ByteString PlayerName
        {
            get { return player_name_; }
            set { player_name_ = value; }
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

        private uint time_;
        public uint Time
        {
            get { return time_; }
            set { time_ = value; }
        }

        public TGuildSafeboxLogTable Clone() { return new TGuildSafeboxLogTable(this); }

        public TGuildSafeboxLogTable(TGuildSafeboxLogTable other) : this()
        {
            type_ = other.type_;
            pid_ = other.pid_;
            player_name_ = other.player_name_;
            item_ = other.item_;
            gold_ = other.gold_;
            time_ = other.time_;
        }

        public override bool Equals(object other) { return Equals(other as TGuildSafeboxLogTable); }
        
        public bool Equals(TGuildSafeboxLogTable other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(TGuildSafeboxLogTable other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
