// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class TPetAdvancedSkillProto : IMessage<TPetAdvancedSkillProto>
    {
        private static readonly MessageParser<TPetAdvancedSkillProto> _parser = new MessageParser<TPetAdvancedSkillProto>(() => new TPetAdvancedSkillProto());
        
        public static MessageParser<TPetAdvancedSkillProto> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public TPetAdvancedSkillProto() { OnConstruction(); }

        partial void OnConstruction();

        private uint apply_;
        public uint Apply
        {
            get { return apply_; }
            set { apply_ = value; }
        }

        private string value_expr_;
        public string ValueExpr
        {
            get { return value_expr_; }
            set { value_expr_ = value; }
        }

        private bool is_heroic_;
        public bool IsHeroic
        {
            get { return is_heroic_; }
            set { is_heroic_ = value; }
        }

        public TPetAdvancedSkillProto Clone() { return new TPetAdvancedSkillProto(this); }

        public TPetAdvancedSkillProto(TPetAdvancedSkillProto other) : this()
        {
            apply_ = other.apply_;
            value_expr_ = other.value_expr_;
            is_heroic_ = other.is_heroic_;
        }

        public override bool Equals(object other) { return Equals(other as TPetAdvancedSkillProto); }
        
        public bool Equals(TPetAdvancedSkillProto other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(TPetAdvancedSkillProto other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
