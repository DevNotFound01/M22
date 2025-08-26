// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCPetSummonPacket : IMessage<GCPetSummonPacket>
    {
        private static readonly MessageParser<GCPetSummonPacket> _parser = new MessageParser<GCPetSummonPacket>(() => new GCPetSummonPacket());
        
        public static MessageParser<GCPetSummonPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCPetSummonPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint vid_;
        public uint Vid
        {
            get { return vid_; }
            set { vid_ = value; }
        }

        private uint item_vnum_;
        public uint ItemVnum
        {
            get { return item_vnum_; }
            set { item_vnum_ = value; }
        }

        private TPetAdvancedTable pet_;
        public TPetAdvancedTable Pet
        {
            get { return pet_; }
            set { pet_ = value; }
        }

        private long next_exp_;
        public long NextExp
        {
            get { return next_exp_; }
            set { next_exp_ = value; }
        }

        public GCPetSummonPacket Clone() { return new GCPetSummonPacket(this); }

        public GCPetSummonPacket(GCPetSummonPacket other) : this()
        {
            vid_ = other.vid_;
            item_vnum_ = other.item_vnum_;
            pet_ = other.pet_;
            next_exp_ = other.next_exp_;
        }

        public override bool Equals(object other) { return Equals(other as GCPetSummonPacket); }
        
        public bool Equals(GCPetSummonPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCPetSummonPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
