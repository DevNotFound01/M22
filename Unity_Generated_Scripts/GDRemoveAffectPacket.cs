// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GDRemoveAffectPacket : IMessage<GDRemoveAffectPacket>
    {
        private static readonly MessageParser<GDRemoveAffectPacket> _parser = new MessageParser<GDRemoveAffectPacket>(() => new GDRemoveAffectPacket());
        
        public static MessageParser<GDRemoveAffectPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GDRemoveAffectPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint pid_;
        public uint Pid
        {
            get { return pid_; }
            set { pid_ = value; }
        }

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

        public GDRemoveAffectPacket Clone() { return new GDRemoveAffectPacket(this); }

        public GDRemoveAffectPacket(GDRemoveAffectPacket other) : this()
        {
            pid_ = other.pid_;
            type_ = other.type_;
            apply_on_ = other.apply_on_;
            apply_value_ = other.apply_value_;
        }

        public override bool Equals(object other) { return Equals(other as GDRemoveAffectPacket); }
        
        public bool Equals(GDRemoveAffectPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GDRemoveAffectPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
