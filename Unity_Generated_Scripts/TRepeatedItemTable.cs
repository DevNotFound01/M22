// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class TRepeatedItemTable : IMessage<TRepeatedItemTable>
    {
        private static readonly MessageParser<TRepeatedItemTable> _parser = new MessageParser<TRepeatedItemTable>(() => new TRepeatedItemTable());
        
        public static MessageParser<TRepeatedItemTable> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public TRepeatedItemTable() { OnConstruction(); }

        partial void OnConstruction();

        private readonly Google.Protobuf.Collections.RepeatedField<TItemTable> data_ = new Google.Protobuf.Collections.RepeatedField<TItemTable>();
        public Google.Protobuf.Collections.RepeatedField<TItemTable> Data { get { return data_; } }

        public TRepeatedItemTable Clone() { return new TRepeatedItemTable(this); }

        public TRepeatedItemTable(TRepeatedItemTable other) : this()
        {
            data_.Add(other.data_);
        }

        public override bool Equals(object other) { return Equals(other as TRepeatedItemTable); }
        
        public bool Equals(TRepeatedItemTable other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(TRepeatedItemTable other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
