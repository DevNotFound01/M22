// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class TRuneProtoTable : IMessage<TRuneProtoTable>
    {
        private static readonly MessageParser<TRuneProtoTable> _parser = new MessageParser<TRuneProtoTable>(() => new TRuneProtoTable());
        
        public static MessageParser<TRuneProtoTable> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public TRuneProtoTable() { OnConstruction(); }

        partial void OnConstruction();

        private uint vnum_;
        public uint Vnum
        {
            get { return vnum_; }
            set { vnum_ = value; }
        }

        private Google.Protobuf.ByteString name_;
        public Google.Protobuf.ByteString Name
        {
            get { return name_; }
            set { name_ = value; }
        }

        private uint group_;
        public uint Group
        {
            get { return group_; }
            set { group_ = value; }
        }

        private uint sub_group_;
        public uint SubGroup
        {
            get { return sub_group_; }
            set { sub_group_ = value; }
        }

        private uint apply_type_;
        public uint ApplyType
        {
            get { return apply_type_; }
            set { apply_type_ = value; }
        }

        private Google.Protobuf.ByteString apply_eval_;
        public Google.Protobuf.ByteString ApplyEval
        {
            get { return apply_eval_; }
            set { apply_eval_ = value; }
        }

        public TRuneProtoTable Clone() { return new TRuneProtoTable(this); }

        public TRuneProtoTable(TRuneProtoTable other) : this()
        {
            vnum_ = other.vnum_;
            name_ = other.name_;
            group_ = other.group_;
            sub_group_ = other.sub_group_;
            apply_type_ = other.apply_type_;
            apply_eval_ = other.apply_eval_;
        }

        public override bool Equals(object other) { return Equals(other as TRuneProtoTable); }
        
        public bool Equals(TRuneProtoTable other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(TRuneProtoTable other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
