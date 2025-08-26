// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCOwnershipPacket : IMessage<GCOwnershipPacket>
    {
        private static readonly MessageParser<GCOwnershipPacket> _parser = new MessageParser<GCOwnershipPacket>(() => new GCOwnershipPacket());
        
        public static MessageParser<GCOwnershipPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCOwnershipPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint owner_vid_;
        public uint OwnerVid
        {
            get { return owner_vid_; }
            set { owner_vid_ = value; }
        }

        private uint victim_vid_;
        public uint VictimVid
        {
            get { return victim_vid_; }
            set { victim_vid_ = value; }
        }

        public GCOwnershipPacket Clone() { return new GCOwnershipPacket(this); }

        public GCOwnershipPacket(GCOwnershipPacket other) : this()
        {
            owner_vid_ = other.owner_vid_;
            victim_vid_ = other.victim_vid_;
        }

        public override bool Equals(object other) { return Equals(other as GCOwnershipPacket); }
        
        public bool Equals(GCOwnershipPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCOwnershipPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
