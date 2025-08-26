// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class TPetAdvancedTable : IMessage<TPetAdvancedTable>
    {
        private static readonly MessageParser<TPetAdvancedTable> _parser = new MessageParser<TPetAdvancedTable>(() => new TPetAdvancedTable());
        
        public static MessageParser<TPetAdvancedTable> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public TPetAdvancedTable() { OnConstruction(); }

        partial void OnConstruction();

        private uint item_id_;
        public uint ItemId
        {
            get { return item_id_; }
            set { item_id_ = value; }
        }

        private string name_;
        public string Name
        {
            get { return name_; }
            set { name_ = value; }
        }

        private uint level_;
        public uint Level
        {
            get { return level_; }
            set { level_ = value; }
        }

        private long exp_;
        public long Exp
        {
            get { return exp_; }
            set { exp_ = value; }
        }

        private long exp_item_;
        public long ExpItem
        {
            get { return exp_item_; }
            set { exp_item_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<TPetAdvancedSkillData> skills_ = new Google.Protobuf.Collections.RepeatedField<TPetAdvancedSkillData>();
        public Google.Protobuf.Collections.RepeatedField<TPetAdvancedSkillData> Skills { get { return skills_; } }

        private readonly Google.Protobuf.Collections.RepeatedField<uint> attr_type_ = new Google.Protobuf.Collections.RepeatedField<uint>();
        public Google.Protobuf.Collections.RepeatedField<uint> AttrType { get { return attr_type_; } }

        private readonly Google.Protobuf.Collections.RepeatedField<uint> attr_level_ = new Google.Protobuf.Collections.RepeatedField<uint>();
        public Google.Protobuf.Collections.RepeatedField<uint> AttrLevel { get { return attr_level_; } }

        private readonly Google.Protobuf.Collections.RepeatedField<bool> attr_can_upgrade_ = new Google.Protobuf.Collections.RepeatedField<bool>();
        public Google.Protobuf.Collections.RepeatedField<bool> AttrCanUpgrade { get { return attr_can_upgrade_; } }

        private uint skillpower_;
        public uint Skillpower
        {
            get { return skillpower_; }
            set { skillpower_ = value; }
        }

        public TPetAdvancedTable Clone() { return new TPetAdvancedTable(this); }

        public TPetAdvancedTable(TPetAdvancedTable other) : this()
        {
            item_id_ = other.item_id_;
            name_ = other.name_;
            level_ = other.level_;
            exp_ = other.exp_;
            exp_item_ = other.exp_item_;
            skills_.Add(other.skills_);
            attr_type_.Add(other.attr_type_);
            attr_level_.Add(other.attr_level_);
            attr_can_upgrade_.Add(other.attr_can_upgrade_);
            skillpower_ = other.skillpower_;
        }

        public override bool Equals(object other) { return Equals(other as TPetAdvancedTable); }
        
        public bool Equals(TPetAdvancedTable other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(TPetAdvancedTable other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
