// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class TMobTable : IMessage<TMobTable>
    {
        private static readonly MessageParser<TMobTable> _parser = new MessageParser<TMobTable>(() => new TMobTable());
        
        public static MessageParser<TMobTable> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public TMobTable() { OnConstruction(); }

        partial void OnConstruction();

        private uint vnum_;
        public uint Vnum
        {
            get { return vnum_; }
            set { vnum_ = value; }
        }

        private Google.Protobuf.ByteString name_;
        public Google.Protobuf.ByteString Name
        {
            get { return name_; }
            set { name_ = value; }
        }

        private uint type_;
        public uint Type
        {
            get { return type_; }
            set { type_ = value; }
        }

        private uint rank_;
        public uint Rank
        {
            get { return rank_; }
            set { rank_ = value; }
        }

        private uint battle_type_;
        public uint BattleType
        {
            get { return battle_type_; }
            set { battle_type_ = value; }
        }

        private uint level_;
        public uint Level
        {
            get { return level_; }
            set { level_ = value; }
        }

        private uint size_;
        public uint Size
        {
            get { return size_; }
            set { size_ = value; }
        }

        private uint gold_min_;
        public uint GoldMin
        {
            get { return gold_min_; }
            set { gold_min_ = value; }
        }

        private uint gold_max_;
        public uint GoldMax
        {
            get { return gold_max_; }
            set { gold_max_ = value; }
        }

        private uint exp_;
        public uint Exp
        {
            get { return exp_; }
            set { exp_ = value; }
        }

        private uint max_hp_;
        public uint MaxHp
        {
            get { return max_hp_; }
            set { max_hp_ = value; }
        }

        private uint regen_cycle_;
        public uint RegenCycle
        {
            get { return regen_cycle_; }
            set { regen_cycle_ = value; }
        }

        private uint regen_percent_;
        public uint RegenPercent
        {
            get { return regen_percent_; }
            set { regen_percent_ = value; }
        }

        private uint def_;
        public uint Def
        {
            get { return def_; }
            set { def_ = value; }
        }

        private uint ai_flag_;
        public uint AiFlag
        {
            get { return ai_flag_; }
            set { ai_flag_ = value; }
        }

        private uint race_flag_;
        public uint RaceFlag
        {
            get { return race_flag_; }
            set { race_flag_ = value; }
        }

        private uint immune_flag_;
        public uint ImmuneFlag
        {
            get { return immune_flag_; }
            set { immune_flag_ = value; }
        }

        private uint str_;
        public uint Str
        {
            get { return str_; }
            set { str_ = value; }
        }

        private uint dex_;
        public uint Dex
        {
            get { return dex_; }
            set { dex_ = value; }
        }

        private uint con_;
        public uint Con
        {
            get { return con_; }
            set { con_ = value; }
        }

        private uint int_;
        public uint Int
        {
            get { return int_; }
            set { int_ = value; }
        }

        private uint damage_min_;
        public uint DamageMin
        {
            get { return damage_min_; }
            set { damage_min_ = value; }
        }

        private uint damage_max_;
        public uint DamageMax
        {
            get { return damage_max_; }
            set { damage_max_ = value; }
        }

        private uint attack_speed_;
        public uint AttackSpeed
        {
            get { return attack_speed_; }
            set { attack_speed_ = value; }
        }

        private uint moving_speed_;
        public uint MovingSpeed
        {
            get { return moving_speed_; }
            set { moving_speed_ = value; }
        }

        private uint aggressive_hp_pct_;
        public uint AggressiveHpPct
        {
            get { return aggressive_hp_pct_; }
            set { aggressive_hp_pct_ = value; }
        }

        private uint aggressive_sight_;
        public uint AggressiveSight
        {
            get { return aggressive_sight_; }
            set { aggressive_sight_ = value; }
        }

        private uint attack_range_;
        public uint AttackRange
        {
            get { return attack_range_; }
            set { attack_range_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<int> enchants_ = new Google.Protobuf.Collections.RepeatedField<int>();
        public Google.Protobuf.Collections.RepeatedField<int> Enchants { get { return enchants_; } }

        private readonly Google.Protobuf.Collections.RepeatedField<int> resists_ = new Google.Protobuf.Collections.RepeatedField<int>();
        public Google.Protobuf.Collections.RepeatedField<int> Resists { get { return resists_; } }

        private uint resurrection_vnum_;
        public uint ResurrectionVnum
        {
            get { return resurrection_vnum_; }
            set { resurrection_vnum_ = value; }
        }

        private uint drop_item_vnum_;
        public uint DropItemVnum
        {
            get { return drop_item_vnum_; }
            set { drop_item_vnum_ = value; }
        }

        private uint mount_capacity_;
        public uint MountCapacity
        {
            get { return mount_capacity_; }
            set { mount_capacity_ = value; }
        }

        private uint on_click_type_;
        public uint OnClickType
        {
            get { return on_click_type_; }
            set { on_click_type_ = value; }
        }

        private uint empire_;
        public uint Empire
        {
            get { return empire_; }
            set { empire_ = value; }
        }

        private Google.Protobuf.ByteString folder_;
        public Google.Protobuf.ByteString Folder
        {
            get { return folder_; }
            set { folder_ = value; }
        }

        private float dam_multiply_;
        public float DamMultiply
        {
            get { return dam_multiply_; }
            set { dam_multiply_ = value; }
        }

        private uint summon_vnum_;
        public uint SummonVnum
        {
            get { return summon_vnum_; }
            set { summon_vnum_ = value; }
        }

        private uint drain_sp_;
        public uint DrainSp
        {
            get { return drain_sp_; }
            set { drain_sp_ = value; }
        }

        private uint mob_color_;
        public uint MobColor
        {
            get { return mob_color_; }
            set { mob_color_ = value; }
        }

        private uint polymorph_item_vnum_;
        public uint PolymorphItemVnum
        {
            get { return polymorph_item_vnum_; }
            set { polymorph_item_vnum_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<TMobSkillLevel> skills_ = new Google.Protobuf.Collections.RepeatedField<TMobSkillLevel>();
        public Google.Protobuf.Collections.RepeatedField<TMobSkillLevel> Skills { get { return skills_; } }

        private uint berserk_point_;
        public uint BerserkPoint
        {
            get { return berserk_point_; }
            set { berserk_point_ = value; }
        }

        private uint stone_skin_point_;
        public uint StoneSkinPoint
        {
            get { return stone_skin_point_; }
            set { stone_skin_point_ = value; }
        }

        private uint god_speed_point_;
        public uint GodSpeedPoint
        {
            get { return god_speed_point_; }
            set { god_speed_point_ = value; }
        }

        private uint death_blow_point_;
        public uint DeathBlowPoint
        {
            get { return death_blow_point_; }
            set { death_blow_point_ = value; }
        }

        private uint revive_point_;
        public uint RevivePoint
        {
            get { return revive_point_; }
            set { revive_point_ = value; }
        }

        private uint healer_point_;
        public uint HealerPoint
        {
            get { return healer_point_; }
            set { healer_point_ = value; }
        }

        private float scaling_size_;
        public float ScalingSize
        {
            get { return scaling_size_; }
            set { scaling_size_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<Google.Protobuf.ByteString> locale_name_ = new Google.Protobuf.Collections.RepeatedField<Google.Protobuf.ByteString>();
        public Google.Protobuf.Collections.RepeatedField<Google.Protobuf.ByteString> LocaleName { get { return locale_name_; } }

        public TMobTable Clone() { return new TMobTable(this); }

        public TMobTable(TMobTable other) : this()
        {
            vnum_ = other.vnum_;
            name_ = other.name_;
            type_ = other.type_;
            rank_ = other.rank_;
            battle_type_ = other.battle_type_;
            level_ = other.level_;
            size_ = other.size_;
            gold_min_ = other.gold_min_;
            gold_max_ = other.gold_max_;
            exp_ = other.exp_;
            max_hp_ = other.max_hp_;
            regen_cycle_ = other.regen_cycle_;
            regen_percent_ = other.regen_percent_;
            def_ = other.def_;
            ai_flag_ = other.ai_flag_;
            race_flag_ = other.race_flag_;
            immune_flag_ = other.immune_flag_;
            str_ = other.str_;
            dex_ = other.dex_;
            con_ = other.con_;
            int_ = other.int_;
            damage_min_ = other.damage_min_;
            damage_max_ = other.damage_max_;
            attack_speed_ = other.attack_speed_;
            moving_speed_ = other.moving_speed_;
            aggressive_hp_pct_ = other.aggressive_hp_pct_;
            aggressive_sight_ = other.aggressive_sight_;
            attack_range_ = other.attack_range_;
            enchants_.Add(other.enchants_);
            resists_.Add(other.resists_);
            resurrection_vnum_ = other.resurrection_vnum_;
            drop_item_vnum_ = other.drop_item_vnum_;
            mount_capacity_ = other.mount_capacity_;
            on_click_type_ = other.on_click_type_;
            empire_ = other.empire_;
            folder_ = other.folder_;
            dam_multiply_ = other.dam_multiply_;
            summon_vnum_ = other.summon_vnum_;
            drain_sp_ = other.drain_sp_;
            mob_color_ = other.mob_color_;
            polymorph_item_vnum_ = other.polymorph_item_vnum_;
            skills_.Add(other.skills_);
            berserk_point_ = other.berserk_point_;
            stone_skin_point_ = other.stone_skin_point_;
            god_speed_point_ = other.god_speed_point_;
            death_blow_point_ = other.death_blow_point_;
            revive_point_ = other.revive_point_;
            healer_point_ = other.healer_point_;
            scaling_size_ = other.scaling_size_;
            locale_name_.Add(other.locale_name_);
        }

        public override bool Equals(object other) { return Equals(other as TMobTable); }
        
        public bool Equals(TMobTable other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(TMobTable other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
