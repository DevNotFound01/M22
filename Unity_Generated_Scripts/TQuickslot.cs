// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace 
{
    public sealed partial class TQuickslot : IMessage<TQuickslot>
    {
        private static readonly MessageParser<TQuickslot> _parser = new MessageParser<TQuickslot>(() => new TQuickslot());
        
        public static MessageParser<TQuickslot> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public TQuickslot() { OnConstruction(); }

        partial void OnConstruction();

        private uint type_;
        public uint Type
        {
            get { return type_; }
            set { type_ = value; }
        }

        private uint pos_;
        public uint Pos
        {
            get { return pos_; }
            set { pos_ = value; }
        }

        public TQuickslot Clone() { return new TQuickslot(this); }

        public TQuickslot(TQuickslot other) : this()
        {
            type_ = other.type_;
            pos_ = other.pos_;
        }

        public override bool Equals(object other) { return Equals(other as TQuickslot); }
        
        public bool Equals(TQuickslot other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(TQuickslot other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
