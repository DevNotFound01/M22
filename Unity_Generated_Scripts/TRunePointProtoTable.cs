// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class TRunePointProtoTable : IMessage<TRunePointProtoTable>
    {
        private static readonly MessageParser<TRunePointProtoTable> _parser = new MessageParser<TRunePointProtoTable>(() => new TRunePointProtoTable());
        
        public static MessageParser<TRunePointProtoTable> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public TRunePointProtoTable() { OnConstruction(); }

        partial void OnConstruction();

        private uint point_;
        public uint Point
        {
            get { return point_; }
            set { point_ = value; }
        }

        private uint refine_proto_;
        public uint RefineProto
        {
            get { return refine_proto_; }
            set { refine_proto_ = value; }
        }

        public TRunePointProtoTable Clone() { return new TRunePointProtoTable(this); }

        public TRunePointProtoTable(TRunePointProtoTable other) : this()
        {
            point_ = other.point_;
            refine_proto_ = other.refine_proto_;
        }

        public override bool Equals(object other) { return Equals(other as TRunePointProtoTable); }
        
        public bool Equals(TRunePointProtoTable other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(TRunePointProtoTable other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
