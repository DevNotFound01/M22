// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCPetUpdateLevelPacket : IMessage<GCPetUpdateLevelPacket>
    {
        private static readonly MessageParser<GCPetUpdateLevelPacket> _parser = new MessageParser<GCPetUpdateLevelPacket>(() => new GCPetUpdateLevelPacket());
        
        public static MessageParser<GCPetUpdateLevelPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCPetUpdateLevelPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint level_;
        public uint Level
        {
            get { return level_; }
            set { level_ = value; }
        }

        private long next_exp_;
        public long NextExp
        {
            get { return next_exp_; }
            set { next_exp_ = value; }
        }

        public GCPetUpdateLevelPacket Clone() { return new GCPetUpdateLevelPacket(this); }

        public GCPetUpdateLevelPacket(GCPetUpdateLevelPacket other) : this()
        {
            level_ = other.level_;
            next_exp_ = other.next_exp_;
        }

        public override bool Equals(object other) { return Equals(other as GCPetUpdateLevelPacket); }
        
        public bool Equals(GCPetUpdateLevelPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCPetUpdateLevelPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
