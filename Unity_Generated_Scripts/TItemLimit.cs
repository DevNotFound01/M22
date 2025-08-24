// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class TItemLimit : IMessage<TItemLimit>
    {
        private static readonly MessageParser<TItemLimit> _parser = new MessageParser<TItemLimit>(() => new TItemLimit());
        
        public static MessageParser<TItemLimit> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public TItemLimit() { OnConstruction(); }

        partial void OnConstruction();

        private uint type_;
        public uint Type
        {
            get { return type_; }
            set { type_ = value; }
        }

        private int value_;
        public int Value
        {
            get { return value_; }
            set { value_ = value; }
        }

        public TItemLimit Clone() { return new TItemLimit(this); }

        public TItemLimit(TItemLimit other) : this()
        {
            type_ = other.type_;
            value_ = other.value_;
        }

        public override bool Equals(object other) { return Equals(other as TItemLimit); }
        
        public bool Equals(TItemLimit other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(TItemLimit other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
