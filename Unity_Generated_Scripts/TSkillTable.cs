// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class TSkillTable : IMessage<TSkillTable>
    {
        private static readonly MessageParser<TSkillTable> _parser = new MessageParser<TSkillTable>(() => new TSkillTable());
        
        public static MessageParser<TSkillTable> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public TSkillTable() { OnConstruction(); }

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

        private uint max_level_;
        public uint MaxLevel
        {
            get { return max_level_; }
            set { max_level_ = value; }
        }

        private uint splash_range_;
        public uint SplashRange
        {
            get { return splash_range_; }
            set { splash_range_ = value; }
        }

        private Google.Protobuf.ByteString point_on_;
        public Google.Protobuf.ByteString PointOn
        {
            get { return point_on_; }
            set { point_on_ = value; }
        }

        private Google.Protobuf.ByteString point_poly_;
        public Google.Protobuf.ByteString PointPoly
        {
            get { return point_poly_; }
            set { point_poly_ = value; }
        }

        private Google.Protobuf.ByteString sp_cost_poly_;
        public Google.Protobuf.ByteString SpCostPoly
        {
            get { return sp_cost_poly_; }
            set { sp_cost_poly_ = value; }
        }

        private Google.Protobuf.ByteString duration_poly_;
        public Google.Protobuf.ByteString DurationPoly
        {
            get { return duration_poly_; }
            set { duration_poly_ = value; }
        }

        private Google.Protobuf.ByteString duration_sp_cost_poly_;
        public Google.Protobuf.ByteString DurationSpCostPoly
        {
            get { return duration_sp_cost_poly_; }
            set { duration_sp_cost_poly_ = value; }
        }

        private Google.Protobuf.ByteString cooldown_poly_;
        public Google.Protobuf.ByteString CooldownPoly
        {
            get { return cooldown_poly_; }
            set { cooldown_poly_ = value; }
        }

        private Google.Protobuf.ByteString master_bonus_poly_;
        public Google.Protobuf.ByteString MasterBonusPoly
        {
            get { return master_bonus_poly_; }
            set { master_bonus_poly_ = value; }
        }

        private Google.Protobuf.ByteString grand_master_add_sp_cost_poly_;
        public Google.Protobuf.ByteString GrandMasterAddSpCostPoly
        {
            get { return grand_master_add_sp_cost_poly_; }
            set { grand_master_add_sp_cost_poly_ = value; }
        }

        private uint flag_;
        public uint Flag
        {
            get { return flag_; }
            set { flag_ = value; }
        }

        private uint affect_flag_;
        public uint AffectFlag
        {
            get { return affect_flag_; }
            set { affect_flag_ = value; }
        }

        private uint affect_flag_legendary_;
        public uint AffectFlagLegendary
        {
            get { return affect_flag_legendary_; }
            set { affect_flag_legendary_ = value; }
        }

        private Google.Protobuf.ByteString point_on2_;
        public Google.Protobuf.ByteString PointOn2
        {
            get { return point_on2_; }
            set { point_on2_ = value; }
        }

        private Google.Protobuf.ByteString point_poly2_;
        public Google.Protobuf.ByteString PointPoly2
        {
            get { return point_poly2_; }
            set { point_poly2_ = value; }
        }

        private Google.Protobuf.ByteString duration_poly2_;
        public Google.Protobuf.ByteString DurationPoly2
        {
            get { return duration_poly2_; }
            set { duration_poly2_ = value; }
        }

        private uint affect_flag2_;
        public uint AffectFlag2
        {
            get { return affect_flag2_; }
            set { affect_flag2_ = value; }
        }

        private uint affect_flag2_legendary_;
        public uint AffectFlag2Legendary
        {
            get { return affect_flag2_legendary_; }
            set { affect_flag2_legendary_ = value; }
        }

        private Google.Protobuf.ByteString point_on3_;
        public Google.Protobuf.ByteString PointOn3
        {
            get { return point_on3_; }
            set { point_on3_ = value; }
        }

        private Google.Protobuf.ByteString point_poly3_;
        public Google.Protobuf.ByteString PointPoly3
        {
            get { return point_poly3_; }
            set { point_poly3_ = value; }
        }

        private Google.Protobuf.ByteString duration_poly3_;
        public Google.Protobuf.ByteString DurationPoly3
        {
            get { return duration_poly3_; }
            set { duration_poly3_ = value; }
        }

        private uint level_step_;
        public uint LevelStep
        {
            get { return level_step_; }
            set { level_step_ = value; }
        }

        private uint level_limit_;
        public uint LevelLimit
        {
            get { return level_limit_; }
            set { level_limit_ = value; }
        }

        private uint pre_skill_vnum_;
        public uint PreSkillVnum
        {
            get { return pre_skill_vnum_; }
            set { pre_skill_vnum_ = value; }
        }

        private uint pre_skill_level_;
        public uint PreSkillLevel
        {
            get { return pre_skill_level_; }
            set { pre_skill_level_ = value; }
        }

        private int max_hit_;
        public int MaxHit
        {
            get { return max_hit_; }
            set { max_hit_ = value; }
        }

        private Google.Protobuf.ByteString splash_around_damage_adjust_poly_;
        public Google.Protobuf.ByteString SplashAroundDamageAdjustPoly
        {
            get { return splash_around_damage_adjust_poly_; }
            set { splash_around_damage_adjust_poly_ = value; }
        }

        private uint skill_attr_type_;
        public uint SkillAttrType
        {
            get { return skill_attr_type_; }
            set { skill_attr_type_ = value; }
        }

        private uint target_range_;
        public uint TargetRange
        {
            get { return target_range_; }
            set { target_range_ = value; }
        }

        public TSkillTable Clone() { return new TSkillTable(this); }

        public TSkillTable(TSkillTable other) : this()
        {
            vnum_ = other.vnum_;
            name_ = other.name_;
            type_ = other.type_;
            max_level_ = other.max_level_;
            splash_range_ = other.splash_range_;
            point_on_ = other.point_on_;
            point_poly_ = other.point_poly_;
            sp_cost_poly_ = other.sp_cost_poly_;
            duration_poly_ = other.duration_poly_;
            duration_sp_cost_poly_ = other.duration_sp_cost_poly_;
            cooldown_poly_ = other.cooldown_poly_;
            master_bonus_poly_ = other.master_bonus_poly_;
            grand_master_add_sp_cost_poly_ = other.grand_master_add_sp_cost_poly_;
            flag_ = other.flag_;
            affect_flag_ = other.affect_flag_;
            affect_flag_legendary_ = other.affect_flag_legendary_;
            point_on2_ = other.point_on2_;
            point_poly2_ = other.point_poly2_;
            duration_poly2_ = other.duration_poly2_;
            affect_flag2_ = other.affect_flag2_;
            affect_flag2_legendary_ = other.affect_flag2_legendary_;
            point_on3_ = other.point_on3_;
            point_poly3_ = other.point_poly3_;
            duration_poly3_ = other.duration_poly3_;
            level_step_ = other.level_step_;
            level_limit_ = other.level_limit_;
            pre_skill_vnum_ = other.pre_skill_vnum_;
            pre_skill_level_ = other.pre_skill_level_;
            max_hit_ = other.max_hit_;
            splash_around_damage_adjust_poly_ = other.splash_around_damage_adjust_poly_;
            skill_attr_type_ = other.skill_attr_type_;
            target_range_ = other.target_range_;
        }

        public override bool Equals(object other) { return Equals(other as TSkillTable); }
        
        public bool Equals(TSkillTable other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(TSkillTable other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
