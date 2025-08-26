// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class TRepeatedMobTable : IMessage<TRepeatedMobTable>
    {
        private static readonly MessageParser<TRepeatedMobTable> _parser = new MessageParser<TRepeatedMobTable>(() => new TRepeatedMobTable());
        
        public static MessageParser<TRepeatedMobTable> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public TRepeatedMobTable() { OnConstruction(); }

        partial void OnConstruction();

        private readonly Google.Protobuf.Collections.RepeatedField<TMobTable> data_ = new Google.Protobuf.Collections.RepeatedField<TMobTable>();
        public Google.Protobuf.Collections.RepeatedField<TMobTable> Data { get { return data_; } }

        public TRepeatedMobTable Clone() { return new TRepeatedMobTable(this); }

        public TRepeatedMobTable(TRepeatedMobTable other) : this()
        {
            data_.Add(other.data_);
        }

        public override bool Equals(object other) { return Equals(other as TRepeatedMobTable); }
        
        public bool Equals(TRepeatedMobTable other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(TRepeatedMobTable other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
