// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCAffectRemovePacket : IMessage<GCAffectRemovePacket>
    {
        private static readonly MessageParser<GCAffectRemovePacket> _parser = new MessageParser<GCAffectRemovePacket>(() => new GCAffectRemovePacket());
        
        public static MessageParser<GCAffectRemovePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCAffectRemovePacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint type_;
        public uint Type
        {
            get { return type_; }
            set { type_ = value; }
        }

        private uint apply_on_;
        public uint ApplyOn
        {
            get { return apply_on_; }
            set { apply_on_ = value; }
        }

        private int apply_value_;
        public int ApplyValue
        {
            get { return apply_value_; }
            set { apply_value_ = value; }
        }

        private uint flag_;
        public uint Flag
        {
            get { return flag_; }
            set { flag_ = value; }
        }

        public GCAffectRemovePacket Clone() { return new GCAffectRemovePacket(this); }

        public GCAffectRemovePacket(GCAffectRemovePacket other) : this()
        {
            type_ = other.type_;
            apply_on_ = other.apply_on_;
            apply_value_ = other.apply_value_;
            flag_ = other.flag_;
        }

        public override bool Equals(object other) { return Equals(other as GCAffectRemovePacket); }
        
        public bool Equals(GCAffectRemovePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCAffectRemovePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
