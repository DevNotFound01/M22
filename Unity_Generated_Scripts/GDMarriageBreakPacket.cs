// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GDMarriageBreakPacket : IMessage<GDMarriageBreakPacket>
    {
        private static readonly MessageParser<GDMarriageBreakPacket> _parser = new MessageParser<GDMarriageBreakPacket>(() => new GDMarriageBreakPacket());
        
        public static MessageParser<GDMarriageBreakPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GDMarriageBreakPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint pid1_;
        public uint Pid1
        {
            get { return pid1_; }
            set { pid1_ = value; }
        }

        private uint pid2_;
        public uint Pid2
        {
            get { return pid2_; }
            set { pid2_ = value; }
        }

        public GDMarriageBreakPacket Clone() { return new GDMarriageBreakPacket(this); }

        public GDMarriageBreakPacket(GDMarriageBreakPacket other) : this()
        {
            pid1_ = other.pid1_;
            pid2_ = other.pid2_;
        }

        public override bool Equals(object other) { return Equals(other as GDMarriageBreakPacket); }
        
        public bool Equals(GDMarriageBreakPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GDMarriageBreakPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
