// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class TBuildingObjectProto : IMessage<TBuildingObjectProto>
    {
        private static readonly MessageParser<TBuildingObjectProto> _parser = new MessageParser<TBuildingObjectProto>(() => new TBuildingObjectProto());
        
        public static MessageParser<TBuildingObjectProto> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public TBuildingObjectProto() { OnConstruction(); }

        partial void OnConstruction();

        private uint vnum_;
        public uint Vnum
        {
            get { return vnum_; }
            set { vnum_ = value; }
        }

        private long price_;
        public long Price
        {
            get { return price_; }
            set { price_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<TBuildingObjectMaterial> materials_ = new Google.Protobuf.Collections.RepeatedField<TBuildingObjectMaterial>();
        public Google.Protobuf.Collections.RepeatedField<TBuildingObjectMaterial> Materials { get { return materials_; } }

        private uint upgrade_vnum_;
        public uint UpgradeVnum
        {
            get { return upgrade_vnum_; }
            set { upgrade_vnum_ = value; }
        }

        private uint upgrade_limit_time_;
        public uint UpgradeLimitTime
        {
            get { return upgrade_limit_time_; }
            set { upgrade_limit_time_ = value; }
        }

        private int life_;
        public int Life
        {
            get { return life_; }
            set { life_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<int> region_ = new Google.Protobuf.Collections.RepeatedField<int>();
        public Google.Protobuf.Collections.RepeatedField<int> Region { get { return region_; } }

        private uint npc_vnum_;
        public uint NpcVnum
        {
            get { return npc_vnum_; }
            set { npc_vnum_ = value; }
        }

        private int npc_x_;
        public int NpcX
        {
            get { return npc_x_; }
            set { npc_x_ = value; }
        }

        private int npc_y_;
        public int NpcY
        {
            get { return npc_y_; }
            set { npc_y_ = value; }
        }

        private uint group_vnum_;
        public uint GroupVnum
        {
            get { return group_vnum_; }
            set { group_vnum_ = value; }
        }

        private uint depend_on_group_vnum_;
        public uint DependOnGroupVnum
        {
            get { return depend_on_group_vnum_; }
            set { depend_on_group_vnum_ = value; }
        }

        public TBuildingObjectProto Clone() { return new TBuildingObjectProto(this); }

        public TBuildingObjectProto(TBuildingObjectProto other) : this()
        {
            vnum_ = other.vnum_;
            price_ = other.price_;
            materials_.Add(other.materials_);
            upgrade_vnum_ = other.upgrade_vnum_;
            upgrade_limit_time_ = other.upgrade_limit_time_;
            life_ = other.life_;
            region_.Add(other.region_);
            npc_vnum_ = other.npc_vnum_;
            npc_x_ = other.npc_x_;
            npc_y_ = other.npc_y_;
            group_vnum_ = other.group_vnum_;
            depend_on_group_vnum_ = other.depend_on_group_vnum_;
        }

        public override bool Equals(object other) { return Equals(other as TBuildingObjectProto); }
        
        public bool Equals(TBuildingObjectProto other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(TBuildingObjectProto other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
