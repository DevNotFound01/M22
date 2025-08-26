// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace 
{
    public sealed partial class TPlayerTable : IMessage<TPlayerTable>
    {
        private static readonly MessageParser<TPlayerTable> _parser = new MessageParser<TPlayerTable>(() => new TPlayerTable());
        
        public static MessageParser<TPlayerTable> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public TPlayerTable() { OnConstruction(); }

        partial void OnConstruction();

        private uint id_;
        public uint Id
        {
            get { return id_; }
            set { id_ = value; }
        }

        private Google.Protobuf.ByteString name_;
        public Google.Protobuf.ByteString Name
        {
            get { return name_; }
            set { name_ = value; }
        }

        private Google.Protobuf.ByteString ip_;
        public Google.Protobuf.ByteString Ip
        {
            get { return ip_; }
            set { ip_ = value; }
        }

        private uint job_;
        public uint Job
        {
            get { return job_; }
            set { job_ = value; }
        }

        private uint voice_;
        public uint Voice
        {
            get { return voice_; }
            set { voice_ = value; }
        }

        private uint level_;
        public uint Level
        {
            get { return level_; }
            set { level_ = value; }
        }

        private uint level_step_;
        public uint LevelStep
        {
            get { return level_step_; }
            set { level_step_ = value; }
        }

        private uint st_;
        public uint St
        {
            get { return st_; }
            set { st_ = value; }
        }

        private uint ht_;
        public uint Ht
        {
            get { return ht_; }
            set { ht_ = value; }
        }

        private uint dx_;
        public uint Dx
        {
            get { return dx_; }
            set { dx_ = value; }
        }

        private uint iq_;
        public uint Iq
        {
            get { return iq_; }
            set { iq_ = value; }
        }

        private uint exp_;
        public uint Exp
        {
            get { return exp_; }
            set { exp_ = value; }
        }

        private long gold_;
        public long Gold
        {
            get { return gold_; }
            set { gold_ = value; }
        }

        private uint dir_;
        public uint Dir
        {
            get { return dir_; }
            set { dir_ = value; }
        }

        private int x_;
        public int X
        {
            get { return x_; }
            set { x_ = value; }
        }

        private int y_;
        public int Y
        {
            get { return y_; }
            set { y_ = value; }
        }

        private uint map_index_;
        public uint MapIndex
        {
            get { return map_index_; }
            set { map_index_ = value; }
        }

        private int exit_x_;
        public int ExitX
        {
            get { return exit_x_; }
            set { exit_x_ = value; }
        }

        private int exit_y_;
        public int ExitY
        {
            get { return exit_y_; }
            set { exit_y_ = value; }
        }

        private uint exit_map_index_;
        public uint ExitMapIndex
        {
            get { return exit_map_index_; }
            set { exit_map_index_ = value; }
        }

        private int hp_;
        public int Hp
        {
            get { return hp_; }
            set { hp_ = value; }
        }

        private int sp_;
        public int Sp
        {
            get { return sp_; }
            set { sp_ = value; }
        }

        private int playtime_;
        public int Playtime
        {
            get { return playtime_; }
            set { playtime_ = value; }
        }

        private int stat_point_;
        public int StatPoint
        {
            get { return stat_point_; }
            set { stat_point_ = value; }
        }

        private int skill_point_;
        public int SkillPoint
        {
            get { return skill_point_; }
            set { skill_point_ = value; }
        }

        private int sub_skill_point_;
        public int SubSkillPoint
        {
            get { return sub_skill_point_; }
            set { sub_skill_point_ = value; }
        }

        private int horse_skill_point_;
        public int HorseSkillPoint
        {
            get { return horse_skill_point_; }
            set { horse_skill_point_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<TPlayerSkill> skills_ = new Google.Protobuf.Collections.RepeatedField<TPlayerSkill>();
        public Google.Protobuf.Collections.RepeatedField<TPlayerSkill> Skills { get { return skills_; } }

        private readonly Google.Protobuf.Collections.RepeatedField<TQuickslot> quickslots_ = new Google.Protobuf.Collections.RepeatedField<TQuickslot>();
        public Google.Protobuf.Collections.RepeatedField<TQuickslot> Quickslots { get { return quickslots_; } }

        private uint part_base_;
        public uint PartBase
        {
            get { return part_base_; }
            set { part_base_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<uint> parts_ = new Google.Protobuf.Collections.RepeatedField<uint>();
        public Google.Protobuf.Collections.RepeatedField<uint> Parts { get { return parts_; } }

        private uint part_hair_base_;
        public uint PartHairBase
        {
            get { return part_hair_base_; }
            set { part_hair_base_ = value; }
        }

        private uint skill_group_;
        public uint SkillGroup
        {
            get { return skill_group_; }
            set { skill_group_ = value; }
        }

        private int alignment_;
        public int Alignment
        {
            get { return alignment_; }
            set { alignment_ = value; }
        }

        private int stat_reset_count_;
        public int StatResetCount
        {
            get { return stat_reset_count_; }
            set { stat_reset_count_ = value; }
        }

        private uint mount_state_;
        public uint MountState
        {
            get { return mount_state_; }
            set { mount_state_ = value; }
        }

        private Google.Protobuf.ByteString mount_name_;
        public Google.Protobuf.ByteString MountName
        {
            get { return mount_name_; }
            set { mount_name_ = value; }
        }

        private uint mount_item_id_;
        public uint MountItemId
        {
            get { return mount_item_id_; }
            set { mount_item_id_ = value; }
        }

        private uint horse_grade_;
        public uint HorseGrade
        {
            get { return horse_grade_; }
            set { horse_grade_ = value; }
        }

        private uint horse_elapsed_time_;
        public uint HorseElapsedTime
        {
            get { return horse_elapsed_time_; }
            set { horse_elapsed_time_ = value; }
        }

        private uint logoff_interval_;
        public uint LogoffInterval
        {
            get { return logoff_interval_; }
            set { logoff_interval_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<int> premium_times_ = new Google.Protobuf.Collections.RepeatedField<int>();
        public Google.Protobuf.Collections.RepeatedField<int> PremiumTimes { get { return premium_times_; } }

        private uint inventory_max_num_;
        public uint InventoryMaxNum
        {
            get { return inventory_max_num_; }
            set { inventory_max_num_ = value; }
        }

        private uint uppitem_inv_max_num_;
        public uint UppitemInvMaxNum
        {
            get { return uppitem_inv_max_num_; }
            set { uppitem_inv_max_num_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<bool> data_changed_ = new Google.Protobuf.Collections.RepeatedField<bool>();
        public Google.Protobuf.Collections.RepeatedField<bool> DataChanged { get { return data_changed_; } }

        private uint last_play_time_;
        public uint LastPlayTime
        {
            get { return last_play_time_; }
            set { last_play_time_ = value; }
        }

        private TRunePageData rune_page_data_;
        public TRunePageData RunePageData
        {
            get { return rune_page_data_; }
            set { rune_page_data_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<uint> runes_ = new Google.Protobuf.Collections.RepeatedField<uint>();
        public Google.Protobuf.Collections.RepeatedField<uint> Runes { get { return runes_; } }

        private uint fish_event_use_count_;
        public uint FishEventUseCount
        {
            get { return fish_event_use_count_; }
            set { fish_event_use_count_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<TPlayerFishEventSlot> fish_slots_ = new Google.Protobuf.Collections.RepeatedField<TPlayerFishEventSlot>();
        public Google.Protobuf.Collections.RepeatedField<TPlayerFishEventSlot> FishSlots { get { return fish_slots_; } }

        private uint fakebuff_skill1_;
        public uint FakebuffSkill1
        {
            get { return fakebuff_skill1_; }
            set { fakebuff_skill1_ = value; }
        }

        private uint fakebuff_skill2_;
        public uint FakebuffSkill2
        {
            get { return fakebuff_skill2_; }
            set { fakebuff_skill2_ = value; }
        }

        private uint fakebuff_skill3_;
        public uint FakebuffSkill3
        {
            get { return fakebuff_skill3_; }
            set { fakebuff_skill3_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<uint> attrtree_ = new Google.Protobuf.Collections.RepeatedField<uint>();
        public Google.Protobuf.Collections.RepeatedField<uint> Attrtree { get { return attrtree_; } }

        private uint equipment_page_index_;
        public uint EquipmentPageIndex
        {
            get { return equipment_page_index_; }
            set { equipment_page_index_ = value; }
        }

        private uint combat_zone_points_;
        public uint CombatZonePoints
        {
            get { return combat_zone_points_; }
            set { combat_zone_points_ = value; }
        }

        private uint animasphere_;
        public uint Animasphere
        {
            get { return animasphere_; }
            set { animasphere_ = value; }
        }

        private uint gaya_;
        public uint Gaya
        {
            get { return gaya_; }
            set { gaya_ = value; }
        }

        private uint skillbook_inv_max_num_;
        public uint SkillbookInvMaxNum
        {
            get { return skillbook_inv_max_num_; }
            set { skillbook_inv_max_num_ = value; }
        }

        private uint stone_inv_max_num_;
        public uint StoneInvMaxNum
        {
            get { return stone_inv_max_num_; }
            set { stone_inv_max_num_ = value; }
        }

        private uint enchant_inv_max_num_;
        public uint EnchantInvMaxNum
        {
            get { return enchant_inv_max_num_; }
            set { enchant_inv_max_num_ = value; }
        }

        public TPlayerTable Clone() { return new TPlayerTable(this); }

        public TPlayerTable(TPlayerTable other) : this()
        {
            id_ = other.id_;
            name_ = other.name_;
            ip_ = other.ip_;
            job_ = other.job_;
            voice_ = other.voice_;
            level_ = other.level_;
            level_step_ = other.level_step_;
            st_ = other.st_;
            ht_ = other.ht_;
            dx_ = other.dx_;
            iq_ = other.iq_;
            exp_ = other.exp_;
            gold_ = other.gold_;
            dir_ = other.dir_;
            x_ = other.x_;
            y_ = other.y_;
            map_index_ = other.map_index_;
            exit_x_ = other.exit_x_;
            exit_y_ = other.exit_y_;
            exit_map_index_ = other.exit_map_index_;
            hp_ = other.hp_;
            sp_ = other.sp_;
            playtime_ = other.playtime_;
            stat_point_ = other.stat_point_;
            skill_point_ = other.skill_point_;
            sub_skill_point_ = other.sub_skill_point_;
            horse_skill_point_ = other.horse_skill_point_;
            skills_.Add(other.skills_);
            quickslots_.Add(other.quickslots_);
            part_base_ = other.part_base_;
            parts_.Add(other.parts_);
            part_hair_base_ = other.part_hair_base_;
            skill_group_ = other.skill_group_;
            alignment_ = other.alignment_;
            stat_reset_count_ = other.stat_reset_count_;
            mount_state_ = other.mount_state_;
            mount_name_ = other.mount_name_;
            mount_item_id_ = other.mount_item_id_;
            horse_grade_ = other.horse_grade_;
            horse_elapsed_time_ = other.horse_elapsed_time_;
            logoff_interval_ = other.logoff_interval_;
            premium_times_.Add(other.premium_times_);
            inventory_max_num_ = other.inventory_max_num_;
            uppitem_inv_max_num_ = other.uppitem_inv_max_num_;
            data_changed_.Add(other.data_changed_);
            last_play_time_ = other.last_play_time_;
            rune_page_data_ = other.rune_page_data_;
            runes_.Add(other.runes_);
            fish_event_use_count_ = other.fish_event_use_count_;
            fish_slots_.Add(other.fish_slots_);
            fakebuff_skill1_ = other.fakebuff_skill1_;
            fakebuff_skill2_ = other.fakebuff_skill2_;
            fakebuff_skill3_ = other.fakebuff_skill3_;
            attrtree_.Add(other.attrtree_);
            equipment_page_index_ = other.equipment_page_index_;
            combat_zone_points_ = other.combat_zone_points_;
            animasphere_ = other.animasphere_;
            gaya_ = other.gaya_;
            skillbook_inv_max_num_ = other.skillbook_inv_max_num_;
            stone_inv_max_num_ = other.stone_inv_max_num_;
            enchant_inv_max_num_ = other.enchant_inv_max_num_;
        }

        public override bool Equals(object other) { return Equals(other as TPlayerTable); }
        
        public bool Equals(TPlayerTable other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(TPlayerTable other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
