// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCCharacterUpdatePacket : IMessage<GCCharacterUpdatePacket>
    {
        private static readonly MessageParser<GCCharacterUpdatePacket> _parser = new MessageParser<GCCharacterUpdatePacket>(() => new GCCharacterUpdatePacket());
        
        public static MessageParser<GCCharacterUpdatePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCCharacterUpdatePacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint vid_;
        public uint Vid
        {
            get { return vid_; }
            set { vid_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<uint> parts_ = new Google.Protobuf.Collections.RepeatedField<uint>();
        public Google.Protobuf.Collections.RepeatedField<uint> Parts { get { return parts_; } }

        private bool acce_sparkle_;
        public bool AcceSparkle
        {
            get { return acce_sparkle_; }
            set { acce_sparkle_ = value; }
        }

        private uint moving_speed_;
        public uint MovingSpeed
        {
            get { return moving_speed_; }
            set { moving_speed_ = value; }
        }

        private uint attack_speed_;
        public uint AttackSpeed
        {
            get { return attack_speed_; }
            set { attack_speed_ = value; }
        }

        private uint state_flag_;
        public uint StateFlag
        {
            get { return state_flag_; }
            set { state_flag_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<uint> affect_flags_ = new Google.Protobuf.Collections.RepeatedField<uint>();
        public Google.Protobuf.Collections.RepeatedField<uint> AffectFlags { get { return affect_flags_; } }

        private AffectColor affect_colors_;
        public AffectColor AffectColors
        {
            get { return affect_colors_; }
            set { affect_colors_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<uint> toggle_shining_flags_ = new Google.Protobuf.Collections.RepeatedField<uint>();
        public Google.Protobuf.Collections.RepeatedField<uint> ToggleShiningFlags { get { return toggle_shining_flags_; } }

        private uint guild_id_;
        public uint GuildId
        {
            get { return guild_id_; }
            set { guild_id_ = value; }
        }

        private int alignment_;
        public int Alignment
        {
            get { return alignment_; }
            set { alignment_ = value; }
        }

        private uint pk_mode_;
        public uint PkMode
        {
            get { return pk_mode_; }
            set { pk_mode_ = value; }
        }

        private uint mount_vnum_;
        public uint MountVnum
        {
            get { return mount_vnum_; }
            set { mount_vnum_ = value; }
        }

        private uint combat_zone_points_;
        public uint CombatZonePoints
        {
            get { return combat_zone_points_; }
            set { combat_zone_points_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<uint> skill_colors_ = new Google.Protobuf.Collections.RepeatedField<uint>();
        public Google.Protobuf.Collections.RepeatedField<uint> SkillColors { get { return skill_colors_; } }

        public GCCharacterUpdatePacket Clone() { return new GCCharacterUpdatePacket(this); }

        public GCCharacterUpdatePacket(GCCharacterUpdatePacket other) : this()
        {
            vid_ = other.vid_;
            parts_.Add(other.parts_);
            acce_sparkle_ = other.acce_sparkle_;
            moving_speed_ = other.moving_speed_;
            attack_speed_ = other.attack_speed_;
            state_flag_ = other.state_flag_;
            affect_flags_.Add(other.affect_flags_);
            affect_colors_ = other.affect_colors_;
            toggle_shining_flags_.Add(other.toggle_shining_flags_);
            guild_id_ = other.guild_id_;
            alignment_ = other.alignment_;
            pk_mode_ = other.pk_mode_;
            mount_vnum_ = other.mount_vnum_;
            combat_zone_points_ = other.combat_zone_points_;
            skill_colors_.Add(other.skill_colors_);
        }

        public override bool Equals(object other) { return Equals(other as GCCharacterUpdatePacket); }
        
        public bool Equals(GCCharacterUpdatePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCCharacterUpdatePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
