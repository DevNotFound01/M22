// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class DGMarriageUpdatePacket : IMessage<DGMarriageUpdatePacket>
    {
        private static readonly MessageParser<DGMarriageUpdatePacket> _parser = new MessageParser<DGMarriageUpdatePacket>(() => new DGMarriageUpdatePacket());
        
        public static MessageParser<DGMarriageUpdatePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public DGMarriageUpdatePacket() { OnConstruction(); }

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

        public DGMarriageUpdatePacket Clone() { return new DGMarriageUpdatePacket(this); }

        public DGMarriageUpdatePacket(DGMarriageUpdatePacket other) : this()
        {
            pid1_ = other.pid1_;
            pid2_ = other.pid2_;
            love_point_ = other.love_point_;
            married_ = other.married_;
        }

        public override bool Equals(object other) { return Equals(other as DGMarriageUpdatePacket); }
        
        public bool Equals(DGMarriageUpdatePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(DGMarriageUpdatePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
