// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class TPetAdvancedAttrProto : IMessage<TPetAdvancedAttrProto>
    {
        private static readonly MessageParser<TPetAdvancedAttrProto> _parser = new MessageParser<TPetAdvancedAttrProto>(() => new TPetAdvancedAttrProto());
        
        public static MessageParser<TPetAdvancedAttrProto> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public TPetAdvancedAttrProto() { OnConstruction(); }

        partial void OnConstruction();

        private uint apply_level_;
        public uint ApplyLevel
        {
            get { return apply_level_; }
            set { apply_level_ = value; }
        }

        private uint apply_type_;
        public uint ApplyType
        {
            get { return apply_type_; }
            set { apply_type_ = value; }
        }

        private float value_;
        public float Value
        {
            get { return value_; }
            set { value_ = value; }
        }

        private uint refine_id_;
        public uint RefineId
        {
            get { return refine_id_; }
            set { refine_id_ = value; }
        }

        private uint required_pet_level_;
        public uint RequiredPetLevel
        {
            get { return required_pet_level_; }
            set { required_pet_level_ = value; }
        }

        public TPetAdvancedAttrProto Clone() { return new TPetAdvancedAttrProto(this); }

        public TPetAdvancedAttrProto(TPetAdvancedAttrProto other) : this()
        {
            apply_level_ = other.apply_level_;
            apply_type_ = other.apply_type_;
            value_ = other.value_;
            refine_id_ = other.refine_id_;
            required_pet_level_ = other.required_pet_level_;
        }

        public override bool Equals(object other) { return Equals(other as TPetAdvancedAttrProto); }
        
        public bool Equals(TPetAdvancedAttrProto other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(TPetAdvancedAttrProto other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
