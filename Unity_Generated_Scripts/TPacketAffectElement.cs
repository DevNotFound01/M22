// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace 
{
    public sealed partial class TPacketAffectElement : IMessage<TPacketAffectElement>
    {
        private static readonly MessageParser<TPacketAffectElement> _parser = new MessageParser<TPacketAffectElement>(() => new TPacketAffectElement());
        
        public static MessageParser<TPacketAffectElement> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public TPacketAffectElement() { OnConstruction(); }

        partial void OnConstruction();

        private uint type_;
        public uint Type
        {
            get { return type_; }
            set { type_ = value; }
        }

        private uint apply_on_;
        public uint ApplyOn
        {
            get { return apply_on_; }
            set { apply_on_ = value; }
        }

        private int apply_value_;
        public int ApplyValue
        {
            get { return apply_value_; }
            set { apply_value_ = value; }
        }

        private uint flag_;
        public uint Flag
        {
            get { return flag_; }
            set { flag_ = value; }
        }

        private int duration_;
        public int Duration
        {
            get { return duration_; }
            set { duration_ = value; }
        }

        private int sp_cost_;
        public int SpCost
        {
            get { return sp_cost_; }
            set { sp_cost_ = value; }
        }

        private uint blend_color_;
        public uint BlendColor
        {
            get { return blend_color_; }
            set { blend_color_ = value; }
        }

        public TPacketAffectElement Clone() { return new TPacketAffectElement(this); }

        public TPacketAffectElement(TPacketAffectElement other) : this()
        {
            type_ = other.type_;
            apply_on_ = other.apply_on_;
            apply_value_ = other.apply_value_;
            flag_ = other.flag_;
            duration_ = other.duration_;
            sp_cost_ = other.sp_cost_;
            blend_color_ = other.blend_color_;
        }

        public override bool Equals(object other) { return Equals(other as TPacketAffectElement); }
        
        public bool Equals(TPacketAffectElement other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(TPacketAffectElement other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
