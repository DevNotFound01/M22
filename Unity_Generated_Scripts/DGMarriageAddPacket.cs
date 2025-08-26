// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class DGMarriageAddPacket : IMessage<DGMarriageAddPacket>
    {
        private static readonly MessageParser<DGMarriageAddPacket> _parser = new MessageParser<DGMarriageAddPacket>(() => new DGMarriageAddPacket());
        
        public static MessageParser<DGMarriageAddPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public DGMarriageAddPacket() { OnConstruction(); }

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

        public DGMarriageAddPacket Clone() { return new DGMarriageAddPacket(this); }

        public DGMarriageAddPacket(DGMarriageAddPacket other) : this()
        {
            pid1_ = other.pid1_;
            pid2_ = other.pid2_;
            marry_time_ = other.marry_time_;
            name1_ = other.name1_;
            name2_ = other.name2_;
        }

        public override bool Equals(object other) { return Equals(other as DGMarriageAddPacket); }
        
        public bool Equals(DGMarriageAddPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(DGMarriageAddPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
