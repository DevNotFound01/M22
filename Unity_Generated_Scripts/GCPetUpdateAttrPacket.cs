// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCPetUpdateAttrPacket : IMessage<GCPetUpdateAttrPacket>
    {
        private static readonly MessageParser<GCPetUpdateAttrPacket> _parser = new MessageParser<GCPetUpdateAttrPacket>(() => new GCPetUpdateAttrPacket());
        
        public static MessageParser<GCPetUpdateAttrPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCPetUpdateAttrPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint index_;
        public uint Index
        {
            get { return index_; }
            set { index_ = value; }
        }

        private uint type_;
        public uint Type
        {
            get { return type_; }
            set { type_ = value; }
        }

        private uint level_;
        public uint Level
        {
            get { return level_; }
            set { level_ = value; }
        }

        private int value_;
        public int Value
        {
            get { return value_; }
            set { value_ = value; }
        }

        private bool can_upgrade_;
        public bool CanUpgrade
        {
            get { return can_upgrade_; }
            set { can_upgrade_ = value; }
        }

        public GCPetUpdateAttrPacket Clone() { return new GCPetUpdateAttrPacket(this); }

        public GCPetUpdateAttrPacket(GCPetUpdateAttrPacket other) : this()
        {
            index_ = other.index_;
            type_ = other.type_;
            level_ = other.level_;
            value_ = other.value_;
            can_upgrade_ = other.can_upgrade_;
        }

        public override bool Equals(object other) { return Equals(other as GCPetUpdateAttrPacket); }
        
        public bool Equals(GCPetUpdateAttrPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCPetUpdateAttrPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
