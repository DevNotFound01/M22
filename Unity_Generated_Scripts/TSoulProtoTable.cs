// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class TSoulProtoTable : IMessage<TSoulProtoTable>
    {
        private static readonly MessageParser<TSoulProtoTable> _parser = new MessageParser<TSoulProtoTable>(() => new TSoulProtoTable());
        
        public static MessageParser<TSoulProtoTable> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public TSoulProtoTable() { OnConstruction(); }

        partial void OnConstruction();

        private uint vnum_;
        public uint Vnum
        {
            get { return vnum_; }
            set { vnum_ = value; }
        }

        private uint soul_type_;
        public uint SoulType
        {
            get { return soul_type_; }
            set { soul_type_ = value; }
        }

        private uint apply_type_;
        public uint ApplyType
        {
            get { return apply_type_; }
            set { apply_type_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<int> apply_values_ = new Google.Protobuf.Collections.RepeatedField<int>();
        public Google.Protobuf.Collections.RepeatedField<int> ApplyValues { get { return apply_values_; } }

        public TSoulProtoTable Clone() { return new TSoulProtoTable(this); }

        public TSoulProtoTable(TSoulProtoTable other) : this()
        {
            vnum_ = other.vnum_;
            soul_type_ = other.soul_type_;
            apply_type_ = other.apply_type_;
            apply_values_.Add(other.apply_values_);
        }

        public override bool Equals(object other) { return Equals(other as TSoulProtoTable); }
        
        public bool Equals(TSoulProtoTable other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(TSoulProtoTable other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
