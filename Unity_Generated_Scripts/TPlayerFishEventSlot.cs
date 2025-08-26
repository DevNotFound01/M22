// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace 
{
    public sealed partial class TPlayerFishEventSlot : IMessage<TPlayerFishEventSlot>
    {
        private static readonly MessageParser<TPlayerFishEventSlot> _parser = new MessageParser<TPlayerFishEventSlot>(() => new TPlayerFishEventSlot());
        
        public static MessageParser<TPlayerFishEventSlot> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public TPlayerFishEventSlot() { OnConstruction(); }

        partial void OnConstruction();

        private bool is_main_;
        public bool IsMain
        {
            get { return is_main_; }
            set { is_main_ = value; }
        }

        private uint shape_;
        public uint Shape
        {
            get { return shape_; }
            set { shape_ = value; }
        }

        public TPlayerFishEventSlot Clone() { return new TPlayerFishEventSlot(this); }

        public TPlayerFishEventSlot(TPlayerFishEventSlot other) : this()
        {
            is_main_ = other.is_main_;
            shape_ = other.shape_;
        }

        public override bool Equals(object other) { return Equals(other as TPlayerFishEventSlot); }
        
        public bool Equals(TPlayerFishEventSlot other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(TPlayerFishEventSlot other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
