// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GDMarriageAddPacket : IMessage<GDMarriageAddPacket>
    {
        private static readonly MessageParser<GDMarriageAddPacket> _parser = new MessageParser<GDMarriageAddPacket>(() => new GDMarriageAddPacket());
        
        public static MessageParser<GDMarriageAddPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GDMarriageAddPacket() { OnConstruction(); }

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

        private uint marry_time_;
        public uint MarryTime
        {
            get { return marry_time_; }
            set { marry_time_ = value; }
        }

        private Google.Protobuf.ByteString name1_;
        public Google.Protobuf.ByteString Name1
        {
            get { return name1_; }
            set { name1_ = value; }
        }

        private Google.Protobuf.ByteString name2_;
        public Google.Protobuf.ByteString Name2
        {
            get { return name2_; }
            set { name2_ = value; }
        }

        public GDMarriageAddPacket Clone() { return new GDMarriageAddPacket(this); }

        public GDMarriageAddPacket(GDMarriageAddPacket other) : this()
        {
            pid1_ = other.pid1_;
            pid2_ = other.pid2_;
            marry_time_ = other.marry_time_;
            name1_ = other.name1_;
            name2_ = other.name2_;
        }

        public override bool Equals(object other) { return Equals(other as GDMarriageAddPacket); }
        
        public bool Equals(GDMarriageAddPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GDMarriageAddPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
