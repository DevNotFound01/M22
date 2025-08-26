// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class TAttrtreeProto : IMessage<TAttrtreeProto>
    {
        private static readonly MessageParser<TAttrtreeProto> _parser = new MessageParser<TAttrtreeProto>(() => new TAttrtreeProto());
        
        public static MessageParser<TAttrtreeProto> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public TAttrtreeProto() { OnConstruction(); }

        partial void OnConstruction();

        private uint row_;
        public uint Row
        {
            get { return row_; }
            set { row_ = value; }
        }

        private uint col_;
        public uint Col
        {
            get { return col_; }
            set { col_ = value; }
        }

        private uint apply_type_;
        public uint ApplyType
        {
            get { return apply_type_; }
            set { apply_type_ = value; }
        }

        private int max_apply_value_;
        public int MaxApplyValue
        {
            get { return max_apply_value_; }
            set { max_apply_value_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<uint> refine_level_ = new Google.Protobuf.Collections.RepeatedField<uint>();
        public Google.Protobuf.Collections.RepeatedField<uint> RefineLevel { get { return refine_level_; } }

        public TAttrtreeProto Clone() { return new TAttrtreeProto(this); }

        public TAttrtreeProto(TAttrtreeProto other) : this()
        {
            row_ = other.row_;
            col_ = other.col_;
            apply_type_ = other.apply_type_;
            max_apply_value_ = other.max_apply_value_;
            refine_level_.Add(other.refine_level_);
        }

        public override bool Equals(object other) { return Equals(other as TAttrtreeProto); }
        
        public bool Equals(TAttrtreeProto other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(TAttrtreeProto other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
