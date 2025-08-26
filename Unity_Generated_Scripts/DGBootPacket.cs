// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class DGBootPacket : IMessage<DGBootPacket>
    {
        private static readonly MessageParser<DGBootPacket> _parser = new MessageParser<DGBootPacket>(() => new DGBootPacket());
        
        public static MessageParser<DGBootPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public DGBootPacket() { OnConstruction(); }

        partial void OnConstruction();

        private readonly Google.Protobuf.Collections.RepeatedField<TMobTable> mobs_ = new Google.Protobuf.Collections.RepeatedField<TMobTable>();
        public Google.Protobuf.Collections.RepeatedField<TMobTable> Mobs { get { return mobs_; } }

        private readonly Google.Protobuf.Collections.RepeatedField<TItemTable> items_ = new Google.Protobuf.Collections.RepeatedField<TItemTable>();
        public Google.Protobuf.Collections.RepeatedField<TItemTable> Items { get { return items_; } }

        private readonly Google.Protobuf.Collections.RepeatedField<TShopTable> shops_ = new Google.Protobuf.Collections.RepeatedField<TShopTable>();
        public Google.Protobuf.Collections.RepeatedField<TShopTable> Shops { get { return shops_; } }

        private readonly Google.Protobuf.Collections.RepeatedField<TSkillTable> skills_ = new Google.Protobuf.Collections.RepeatedField<TSkillTable>();
        public Google.Protobuf.Collections.RepeatedField<TSkillTable> Skills { get { return skills_; } }

        private readonly Google.Protobuf.Collections.RepeatedField<TRefineTable> refines_ = new Google.Protobuf.Collections.RepeatedField<TRefineTable>();
        public Google.Protobuf.Collections.RepeatedField<TRefineTable> Refines { get { return refines_; } }

        private readonly Google.Protobuf.Collections.RepeatedField<TItemAttrTable> attrs_ = new Google.Protobuf.Collections.RepeatedField<TItemAttrTable>();
        public Google.Protobuf.Collections.RepeatedField<TItemAttrTable> Attrs { get { return attrs_; } }

        private readonly Google.Protobuf.Collections.RepeatedField<TItemAttrTable> rare_attrs_ = new Google.Protobuf.Collections.RepeatedField<TItemAttrTable>();
        public Google.Protobuf.Collections.RepeatedField<TItemAttrTable> RareAttrs { get { return rare_attrs_; } }

        private readonly Google.Protobuf.Collections.RepeatedField<TItemAttrTable> costume_attrs_ = new Google.Protobuf.Collections.RepeatedField<TItemAttrTable>();
        public Google.Protobuf.Collections.RepeatedField<TItemAttrTable> CostumeAttrs { get { return costume_attrs_; } }

        private readonly Google.Protobuf.Collections.RepeatedField<TBuildingLand> lands_ = new Google.Protobuf.Collections.RepeatedField<TBuildingLand>();
        public Google.Protobuf.Collections.RepeatedField<TBuildingLand> Lands { get { return lands_; } }

        private readonly Google.Protobuf.Collections.RepeatedField<TBuildingObjectProto> object_protos_ = new Google.Protobuf.Collections.RepeatedField<TBuildingObjectProto>();
        public Google.Protobuf.Collections.RepeatedField<TBuildingObjectProto> ObjectProtos { get { return object_protos_; } }

        private readonly Google.Protobuf.Collections.RepeatedField<TBuildingObject> objects_ = new Google.Protobuf.Collections.RepeatedField<TBuildingObject>();
        public Google.Protobuf.Collections.RepeatedField<TBuildingObject> Objects { get { return objects_; } }

        private readonly Google.Protobuf.Collections.RepeatedField<TGuildSafeboxInitial> guild_safeboxes_ = new Google.Protobuf.Collections.RepeatedField<TGuildSafeboxInitial>();
        public Google.Protobuf.Collections.RepeatedField<TGuildSafeboxInitial> GuildSafeboxes { get { return guild_safeboxes_; } }

        private readonly Google.Protobuf.Collections.RepeatedField<THorseUpgradeProto> horse_upgrades_ = new Google.Protobuf.Collections.RepeatedField<THorseUpgradeProto>();
        public Google.Protobuf.Collections.RepeatedField<THorseUpgradeProto> HorseUpgrades { get { return horse_upgrades_; } }

        private readonly Google.Protobuf.Collections.RepeatedField<THorseBonusProto> horse_boni_ = new Google.Protobuf.Collections.RepeatedField<THorseBonusProto>();
        public Google.Protobuf.Collections.RepeatedField<THorseBonusProto> HorseBoni { get { return horse_boni_; } }

        private readonly Google.Protobuf.Collections.RepeatedField<TGayaShopData> gaya_shops_ = new Google.Protobuf.Collections.RepeatedField<TGayaShopData>();
        public Google.Protobuf.Collections.RepeatedField<TGayaShopData> GayaShops { get { return gaya_shops_; } }

        private readonly Google.Protobuf.Collections.RepeatedField<TAttrtreeProto> attrtrees_ = new Google.Protobuf.Collections.RepeatedField<TAttrtreeProto>();
        public Google.Protobuf.Collections.RepeatedField<TAttrtreeProto> Attrtrees { get { return attrtrees_; } }

        private readonly Google.Protobuf.Collections.RepeatedField<TRuneProtoTable> runes_ = new Google.Protobuf.Collections.RepeatedField<TRuneProtoTable>();
        public Google.Protobuf.Collections.RepeatedField<TRuneProtoTable> Runes { get { return runes_; } }

        private readonly Google.Protobuf.Collections.RepeatedField<TRunePointProtoTable> rune_points_ = new Google.Protobuf.Collections.RepeatedField<TRunePointProtoTable>();
        public Google.Protobuf.Collections.RepeatedField<TRunePointProtoTable> RunePoints { get { return rune_points_; } }

        private readonly Google.Protobuf.Collections.RepeatedField<TXmasRewards> xmas_rewards_ = new Google.Protobuf.Collections.RepeatedField<TXmasRewards>();
        public Google.Protobuf.Collections.RepeatedField<TXmasRewards> XmasRewards { get { return xmas_rewards_; } }

        private readonly Google.Protobuf.Collections.RepeatedField<TSoulProtoTable> soul_protos_ = new Google.Protobuf.Collections.RepeatedField<TSoulProtoTable>();
        public Google.Protobuf.Collections.RepeatedField<TSoulProtoTable> SoulProtos { get { return soul_protos_; } }

        private TItemIDRangeTable item_id_range_;
        public TItemIDRangeTable ItemIdRange
        {
            get { return item_id_range_; }
            set { item_id_range_ = value; }
        }

        private TItemIDRangeTable item_id_range_spare_;
        public TItemIDRangeTable ItemIdRangeSpare
        {
            get { return item_id_range_spare_; }
            set { item_id_range_spare_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<TAdminInfo> admins_ = new Google.Protobuf.Collections.RepeatedField<TAdminInfo>();
        public Google.Protobuf.Collections.RepeatedField<TAdminInfo> Admins { get { return admins_; } }

        private readonly Google.Protobuf.Collections.RepeatedField<uint> admin_configs_ = new Google.Protobuf.Collections.RepeatedField<uint>();
        public Google.Protobuf.Collections.RepeatedField<uint> AdminConfigs { get { return admin_configs_; } }

        private uint current_time_;
        public uint CurrentTime
        {
            get { return current_time_; }
            set { current_time_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<TPetAdvancedSkillProto> pet_skills_ = new Google.Protobuf.Collections.RepeatedField<TPetAdvancedSkillProto>();
        public Google.Protobuf.Collections.RepeatedField<TPetAdvancedSkillProto> PetSkills { get { return pet_skills_; } }

        private readonly Google.Protobuf.Collections.RepeatedField<TPetAdvancedEvolveProto> pet_evolves_ = new Google.Protobuf.Collections.RepeatedField<TPetAdvancedEvolveProto>();
        public Google.Protobuf.Collections.RepeatedField<TPetAdvancedEvolveProto> PetEvolves { get { return pet_evolves_; } }

        private readonly Google.Protobuf.Collections.RepeatedField<TPetAdvancedAttrProto> pet_attrs_ = new Google.Protobuf.Collections.RepeatedField<TPetAdvancedAttrProto>();
        public Google.Protobuf.Collections.RepeatedField<TPetAdvancedAttrProto> PetAttrs { get { return pet_attrs_; } }

        private readonly Google.Protobuf.Collections.RepeatedField<TCrystalProto> crystal_protos_ = new Google.Protobuf.Collections.RepeatedField<TCrystalProto>();
        public Google.Protobuf.Collections.RepeatedField<TCrystalProto> CrystalProtos { get { return crystal_protos_; } }

        public DGBootPacket Clone() { return new DGBootPacket(this); }

        public DGBootPacket(DGBootPacket other) : this()
        {
            mobs_.Add(other.mobs_);
            items_.Add(other.items_);
            shops_.Add(other.shops_);
            skills_.Add(other.skills_);
            refines_.Add(other.refines_);
            attrs_.Add(other.attrs_);
            rare_attrs_.Add(other.rare_attrs_);
            costume_attrs_.Add(other.costume_attrs_);
            lands_.Add(other.lands_);
            object_protos_.Add(other.object_protos_);
            objects_.Add(other.objects_);
            guild_safeboxes_.Add(other.guild_safeboxes_);
            horse_upgrades_.Add(other.horse_upgrades_);
            horse_boni_.Add(other.horse_boni_);
            gaya_shops_.Add(other.gaya_shops_);
            attrtrees_.Add(other.attrtrees_);
            runes_.Add(other.runes_);
            rune_points_.Add(other.rune_points_);
            xmas_rewards_.Add(other.xmas_rewards_);
            soul_protos_.Add(other.soul_protos_);
            item_id_range_ = other.item_id_range_;
            item_id_range_spare_ = other.item_id_range_spare_;
            admins_.Add(other.admins_);
            admin_configs_.Add(other.admin_configs_);
            current_time_ = other.current_time_;
            pet_skills_.Add(other.pet_skills_);
            pet_evolves_.Add(other.pet_evolves_);
            pet_attrs_.Add(other.pet_attrs_);
            crystal_protos_.Add(other.crystal_protos_);
        }

        public override bool Equals(object other) { return Equals(other as DGBootPacket); }
        
        public bool Equals(DGBootPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(DGBootPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
