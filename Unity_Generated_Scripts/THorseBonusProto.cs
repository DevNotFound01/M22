// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class THorseBonusProto : IMessage<THorseBonusProto>
    {
        private static readonly MessageParser<THorseBonusProto> _parser = new MessageParser<THorseBonusProto>(() => new THorseBonusProto());
        
        public static MessageParser<THorseBonusProto> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public THorseBonusProto() { OnConstruction(); }

        partial void OnConstruction();

        private uint level_;
        public uint Level
        {
            get { return level_; }
            set { level_ = value; }
        }

        private uint max_hp_;
        public uint MaxHp
        {
            get { return max_hp_; }
            set { max_hp_ = value; }
        }

        private uint max_hp_item_;
        public uint MaxHpItem
        {
            get { return max_hp_item_; }
            set { max_hp_item_ = value; }
        }

        private uint armor_pct_;
        public uint ArmorPct
        {
            get { return armor_pct_; }
            set { armor_pct_ = value; }
        }

        private uint armor_item_;
        public uint ArmorItem
        {
            get { return armor_item_; }
            set { armor_item_ = value; }
        }

        private uint monster_pct_;
        public uint MonsterPct
        {
            get { return monster_pct_; }
            set { monster_pct_ = value; }
        }

        private uint monster_item_;
        public uint MonsterItem
        {
            get { return monster_item_; }
            set { monster_item_ = value; }
        }

        private uint item_count_;
        public uint ItemCount
        {
            get { return item_count_; }
            set { item_count_ = value; }
        }

        public THorseBonusProto Clone() { return new THorseBonusProto(this); }

        public THorseBonusProto(THorseBonusProto other) : this()
        {
            level_ = other.level_;
            max_hp_ = other.max_hp_;
            max_hp_item_ = other.max_hp_item_;
            armor_pct_ = other.armor_pct_;
            armor_item_ = other.armor_item_;
            monster_pct_ = other.monster_pct_;
            monster_item_ = other.monster_item_;
            item_count_ = other.item_count_;
        }

        public override bool Equals(object other) { return Equals(other as THorseBonusProto); }
        
        public bool Equals(THorseBonusProto other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(THorseBonusProto other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
