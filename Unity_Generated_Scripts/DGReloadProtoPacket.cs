// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class DGReloadProtoPacket : IMessage<DGReloadProtoPacket>
    {
        private static readonly MessageParser<DGReloadProtoPacket> _parser = new MessageParser<DGReloadProtoPacket>(() => new DGReloadProtoPacket());
        
        public static MessageParser<DGReloadProtoPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public DGReloadProtoPacket() { OnConstruction(); }

        partial void OnConstruction();

        private readonly Google.Protobuf.Collections.RepeatedField<TSkillTable> skills_ = new Google.Protobuf.Collections.RepeatedField<TSkillTable>();
        public Google.Protobuf.Collections.RepeatedField<TSkillTable> Skills { get { return skills_; } }

        private readonly Google.Protobuf.Collections.RepeatedField<TItemTable> items_ = new Google.Protobuf.Collections.RepeatedField<TItemTable>();
        public Google.Protobuf.Collections.RepeatedField<TItemTable> Items { get { return items_; } }

        private readonly Google.Protobuf.Collections.RepeatedField<TMobTable> mobs_ = new Google.Protobuf.Collections.RepeatedField<TMobTable>();
        public Google.Protobuf.Collections.RepeatedField<TMobTable> Mobs { get { return mobs_; } }

        private readonly Google.Protobuf.Collections.RepeatedField<TShopTable> shops_ = new Google.Protobuf.Collections.RepeatedField<TShopTable>();
        public Google.Protobuf.Collections.RepeatedField<TShopTable> Shops { get { return shops_; } }

        private readonly Google.Protobuf.Collections.RepeatedField<TSoulProtoTable> soul_protos_ = new Google.Protobuf.Collections.RepeatedField<TSoulProtoTable>();
        public Google.Protobuf.Collections.RepeatedField<TSoulProtoTable> SoulProtos { get { return soul_protos_; } }

        private readonly Google.Protobuf.Collections.RepeatedField<TPetAdvancedSkillProto> pet_skills_ = new Google.Protobuf.Collections.RepeatedField<TPetAdvancedSkillProto>();
        public Google.Protobuf.Collections.RepeatedField<TPetAdvancedSkillProto> PetSkills { get { return pet_skills_; } }

        private readonly Google.Protobuf.Collections.RepeatedField<TPetAdvancedEvolveProto> pet_evolves_ = new Google.Protobuf.Collections.RepeatedField<TPetAdvancedEvolveProto>();
        public Google.Protobuf.Collections.RepeatedField<TPetAdvancedEvolveProto> PetEvolves { get { return pet_evolves_; } }

        private readonly Google.Protobuf.Collections.RepeatedField<TPetAdvancedAttrProto> pet_attrs_ = new Google.Protobuf.Collections.RepeatedField<TPetAdvancedAttrProto>();
        public Google.Protobuf.Collections.RepeatedField<TPetAdvancedAttrProto> PetAttrs { get { return pet_attrs_; } }

        public DGReloadProtoPacket Clone() { return new DGReloadProtoPacket(this); }

        public DGReloadProtoPacket(DGReloadProtoPacket other) : this()
        {
            skills_.Add(other.skills_);
            items_.Add(other.items_);
            mobs_.Add(other.mobs_);
            shops_.Add(other.shops_);
            soul_protos_.Add(other.soul_protos_);
            pet_skills_.Add(other.pet_skills_);
            pet_evolves_.Add(other.pet_evolves_);
            pet_attrs_.Add(other.pet_attrs_);
        }

        public override bool Equals(object other) { return Equals(other as DGReloadProtoPacket); }
        
        public bool Equals(DGReloadProtoPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(DGReloadProtoPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
