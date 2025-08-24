// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GDAddAffectPacket : IMessage<GDAddAffectPacket>
    {
        private static readonly MessageParser<GDAddAffectPacket> _parser = new MessageParser<GDAddAffectPacket>(() => new GDAddAffectPacket());
        
        public static MessageParser<GDAddAffectPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GDAddAffectPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint pid_;
        public uint Pid
        {
            get { return pid_; }
            set { pid_ = value; }
        }

        private TPacketAffectElement elem_;
        public TPacketAffectElement Elem
        {
            get { return elem_; }
            set { elem_ = value; }
        }

        public GDAddAffectPacket Clone() { return new GDAddAffectPacket(this); }

        public GDAddAffectPacket(GDAddAffectPacket other) : this()
        {
            pid_ = other.pid_;
            elem_ = other.elem_;
        }

        public override bool Equals(object other) { return Equals(other as GDAddAffectPacket); }
        
        public bool Equals(GDAddAffectPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GDAddAffectPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
