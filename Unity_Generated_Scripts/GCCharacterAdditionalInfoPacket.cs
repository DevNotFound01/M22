// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCCharacterAdditionalInfoPacket : IMessage<GCCharacterAdditionalInfoPacket>
    {
        private static readonly MessageParser<GCCharacterAdditionalInfoPacket> _parser = new MessageParser<GCCharacterAdditionalInfoPacket>(() => new GCCharacterAdditionalInfoPacket());
        
        public static MessageParser<GCCharacterAdditionalInfoPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCCharacterAdditionalInfoPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint vid_;
        public uint Vid
        {
            get { return vid_; }
            set { vid_ = value; }
        }

        private Google.Protobuf.ByteString name_;
        public Google.Protobuf.ByteString Name
        {
            get { return name_; }
            set { name_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<uint> parts_ = new Google.Protobuf.Collections.RepeatedField<uint>();
        public Google.Protobuf.Collections.RepeatedField<uint> Parts { get { return parts_; } }

        private bool acce_sparkle_;
        public bool AcceSparkle
        {
            get { return acce_sparkle_; }
            set { acce_sparkle_ = value; }
        }

        private uint empire_;
        public uint Empire
        {
            get { return empire_; }
            set { empire_ = value; }
        }

        private uint guild_id_;
        public uint GuildId
        {
            get { return guild_id_; }
            set { guild_id_ = value; }
        }

        private uint level_;
        public uint Level
        {
            get { return level_; }
            set { level_ = value; }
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

        private int locale_;
        public int Locale
        {
            get { return locale_; }
            set { locale_ = value; }
        }

        private int pvp_team_;
        public int PvpTeam
        {
            get { return pvp_team_; }
            set { pvp_team_ = value; }
        }

        private uint combat_zone_rank_;
        public uint CombatZoneRank
        {
            get { return combat_zone_rank_; }
            set { combat_zone_rank_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<uint> skill_colors_ = new Google.Protobuf.Collections.RepeatedField<uint>();
        public Google.Protobuf.Collections.RepeatedField<uint> SkillColors { get { return skill_colors_; } }

        private float mob_scale_;
        public float MobScale
        {
            get { return mob_scale_; }
            set { mob_scale_ = value; }
        }

        public GCCharacterAdditionalInfoPacket Clone() { return new GCCharacterAdditionalInfoPacket(this); }

        public GCCharacterAdditionalInfoPacket(GCCharacterAdditionalInfoPacket other) : this()
        {
            vid_ = other.vid_;
            name_ = other.name_;
            parts_.Add(other.parts_);
            acce_sparkle_ = other.acce_sparkle_;
            empire_ = other.empire_;
            guild_id_ = other.guild_id_;
            level_ = other.level_;
            alignment_ = other.alignment_;
            pk_mode_ = other.pk_mode_;
            mount_vnum_ = other.mount_vnum_;
            locale_ = other.locale_;
            pvp_team_ = other.pvp_team_;
            combat_zone_rank_ = other.combat_zone_rank_;
            skill_colors_.Add(other.skill_colors_);
            mob_scale_ = other.mob_scale_;
        }

        public override bool Equals(object other) { return Equals(other as GCCharacterAdditionalInfoPacket); }
        
        public bool Equals(GCCharacterAdditionalInfoPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCCharacterAdditionalInfoPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
