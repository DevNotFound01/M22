// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GDSelectUpdateHairPacket : IMessage<GDSelectUpdateHairPacket>
    {
        private static readonly MessageParser<GDSelectUpdateHairPacket> _parser = new MessageParser<GDSelectUpdateHairPacket>(() => new GDSelectUpdateHairPacket());
        
        public static MessageParser<GDSelectUpdateHairPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GDSelectUpdateHairPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint pid_;
        public uint Pid
        {
            get { return pid_; }
            set { pid_ = value; }
        }

        private uint hair_part_;
        public uint HairPart
        {
            get { return hair_part_; }
            set { hair_part_ = value; }
        }

        private uint hair_base_part_;
        public uint HairBasePart
        {
            get { return hair_base_part_; }
            set { hair_base_part_ = value; }
        }

        public GDSelectUpdateHairPacket Clone() { return new GDSelectUpdateHairPacket(this); }

        public GDSelectUpdateHairPacket(GDSelectUpdateHairPacket other) : this()
        {
            pid_ = other.pid_;
            hair_part_ = other.hair_part_;
            hair_base_part_ = other.hair_base_part_;
        }

        public override bool Equals(object other) { return Equals(other as GDSelectUpdateHairPacket); }
        
        public bool Equals(GDSelectUpdateHairPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GDSelectUpdateHairPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
