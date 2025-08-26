// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GDMarriageUpdatePacket : IMessage<GDMarriageUpdatePacket>
    {
        private static readonly MessageParser<GDMarriageUpdatePacket> _parser = new MessageParser<GDMarriageUpdatePacket>(() => new GDMarriageUpdatePacket());
        
        public static MessageParser<GDMarriageUpdatePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GDMarriageUpdatePacket() { OnConstruction(); }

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

        private int love_point_;
        public int LovePoint
        {
            get { return love_point_; }
            set { love_point_ = value; }
        }

        private bool married_;
        public bool Married
        {
            get { return married_; }
            set { married_ = value; }
        }

        public GDMarriageUpdatePacket Clone() { return new GDMarriageUpdatePacket(this); }

        public GDMarriageUpdatePacket(GDMarriageUpdatePacket other) : this()
        {
            pid1_ = other.pid1_;
            pid2_ = other.pid2_;
            love_point_ = other.love_point_;
            married_ = other.married_;
        }

        public override bool Equals(object other) { return Equals(other as GDMarriageUpdatePacket); }
        
        public bool Equals(GDMarriageUpdatePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GDMarriageUpdatePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
