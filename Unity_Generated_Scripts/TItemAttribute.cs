// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class TItemAttribute : IMessage<TItemAttribute>
    {
        private static readonly MessageParser<TItemAttribute> _parser = new MessageParser<TItemAttribute>(() => new TItemAttribute());
        
        public static MessageParser<TItemAttribute> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public TItemAttribute() { OnConstruction(); }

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

        public TItemAttribute Clone() { return new TItemAttribute(this); }

        public TItemAttribute(TItemAttribute other) : this()
        {
            type_ = other.type_;
            value_ = other.value_;
        }

        public override bool Equals(object other) { return Equals(other as TItemAttribute); }
        
        public bool Equals(TItemAttribute other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(TItemAttribute other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
