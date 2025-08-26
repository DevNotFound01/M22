// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class TPetAdvancedEvolveProto : IMessage<TPetAdvancedEvolveProto>
    {
        private static readonly MessageParser<TPetAdvancedEvolveProto> _parser = new MessageParser<TPetAdvancedEvolveProto>(() => new TPetAdvancedEvolveProto());
        
        public static MessageParser<TPetAdvancedEvolveProto> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public TPetAdvancedEvolveProto() { OnConstruction(); }

        partial void OnConstruction();

        private uint level_;
        public uint Level
        {
            get { return level_; }
            set { level_ = value; }
        }

        private string name_;
        public string Name
        {
            get { return name_; }
            set { name_ = value; }
        }

        private uint refine_id_;
        public uint RefineId
        {
            get { return refine_id_; }
            set { refine_id_ = value; }
        }

        private float scale_;
        public float Scale
        {
            get { return scale_; }
            set { scale_ = value; }
        }

        private uint normal_skill_count_;
        public uint NormalSkillCount
        {
            get { return normal_skill_count_; }
            set { normal_skill_count_ = value; }
        }

        private uint heroic_skill_count_;
        public uint HeroicSkillCount
        {
            get { return heroic_skill_count_; }
            set { heroic_skill_count_ = value; }
        }

        private uint skillpower_;
        public uint Skillpower
        {
            get { return skillpower_; }
            set { skillpower_ = value; }
        }

        private bool skillpower_rerollable_;
        public bool SkillpowerRerollable
        {
            get { return skillpower_rerollable_; }
            set { skillpower_rerollable_ = value; }
        }

        public TPetAdvancedEvolveProto Clone() { return new TPetAdvancedEvolveProto(this); }

        public TPetAdvancedEvolveProto(TPetAdvancedEvolveProto other) : this()
        {
            level_ = other.level_;
            name_ = other.name_;
            refine_id_ = other.refine_id_;
            scale_ = other.scale_;
            normal_skill_count_ = other.normal_skill_count_;
            heroic_skill_count_ = other.heroic_skill_count_;
            skillpower_ = other.skillpower_;
            skillpower_rerollable_ = other.skillpower_rerollable_;
        }

        public override bool Equals(object other) { return Equals(other as TPetAdvancedEvolveProto); }
        
        public bool Equals(TPetAdvancedEvolveProto other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(TPetAdvancedEvolveProto other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
