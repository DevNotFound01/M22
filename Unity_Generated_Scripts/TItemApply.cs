// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class TItemApply : IMessage<TItemApply>
    {
        private static readonly MessageParser<TItemApply> _parser = new MessageParser<TItemApply>(() => new TItemApply());
        
        public static MessageParser<TItemApply> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public TItemApply() { OnConstruction(); }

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

        public TItemApply Clone() { return new TItemApply(this); }

        public TItemApply(TItemApply other) : this()
        {
            type_ = other.type_;
            value_ = other.value_;
        }

        public override bool Equals(object other) { return Equals(other as TItemApply); }
        
        public bool Equals(TItemApply other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(TItemApply other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
