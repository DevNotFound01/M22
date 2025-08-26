// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCPetUpdateSkillpowerPacket : IMessage<GCPetUpdateSkillpowerPacket>
    {
        private static readonly MessageParser<GCPetUpdateSkillpowerPacket> _parser = new MessageParser<GCPetUpdateSkillpowerPacket>(() => new GCPetUpdateSkillpowerPacket());
        
        public static MessageParser<GCPetUpdateSkillpowerPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCPetUpdateSkillpowerPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint power_;
        public uint Power
        {
            get { return power_; }
            set { power_ = value; }
        }

        public GCPetUpdateSkillpowerPacket Clone() { return new GCPetUpdateSkillpowerPacket(this); }

        public GCPetUpdateSkillpowerPacket(GCPetUpdateSkillpowerPacket other) : this()
        {
            power_ = other.power_;
        }

        public override bool Equals(object other) { return Equals(other as GCPetUpdateSkillpowerPacket); }
        
        public bool Equals(GCPetUpdateSkillpowerPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCPetUpdateSkillpowerPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
