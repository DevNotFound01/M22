// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace 
{
    public sealed partial class TPlayerSkill : IMessage<TPlayerSkill>
    {
        private static readonly MessageParser<TPlayerSkill> _parser = new MessageParser<TPlayerSkill>(() => new TPlayerSkill());
        
        public static MessageParser<TPlayerSkill> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public TPlayerSkill() { OnConstruction(); }

        partial void OnConstruction();

        private uint master_type_;
        public uint MasterType
        {
            get { return master_type_; }
            set { master_type_ = value; }
        }

        private uint level_;
        public uint Level
        {
            get { return level_; }
            set { level_ = value; }
        }

        private uint next_read_;
        public uint NextRead
        {
            get { return next_read_; }
            set { next_read_ = value; }
        }

        private uint color_;
        public uint Color
        {
            get { return color_; }
            set { color_ = value; }
        }

        private bool can_change_color_;
        public bool CanChangeColor
        {
            get { return can_change_color_; }
            set { can_change_color_ = value; }
        }

        private bool changed_;
        public bool Changed
        {
            get { return changed_; }
            set { changed_ = value; }
        }

        public TPlayerSkill Clone() { return new TPlayerSkill(this); }

        public TPlayerSkill(TPlayerSkill other) : this()
        {
            master_type_ = other.master_type_;
            level_ = other.level_;
            next_read_ = other.next_read_;
            color_ = other.color_;
            can_change_color_ = other.can_change_color_;
            changed_ = other.changed_;
        }

        public override bool Equals(object other) { return Equals(other as TPlayerSkill); }
        
        public bool Equals(TPlayerSkill other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(TPlayerSkill other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
