// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GGDmgRankingUpdatePacket : IMessage<GGDmgRankingUpdatePacket>
    {
        private static readonly MessageParser<GGDmgRankingUpdatePacket> _parser = new MessageParser<GGDmgRankingUpdatePacket>(() => new GGDmgRankingUpdatePacket());
        
        public static MessageParser<GGDmgRankingUpdatePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GGDmgRankingUpdatePacket() { OnConstruction(); }

        partial void OnConstruction();

        private Google.Protobuf.ByteString name_;
        public Google.Protobuf.ByteString Name
        {
            get { return name_; }
            set { name_ = value; }
        }

        private int dmg_;
        public int Dmg
        {
            get { return dmg_; }
            set { dmg_ = value; }
        }

        private uint type_;
        public uint Type
        {
            get { return type_; }
            set { type_ = value; }
        }

        private Entry data_;
        public Entry Data
        {
            get { return data_; }
            set { data_ = value; }
        }

        public GGDmgRankingUpdatePacket Clone() { return new GGDmgRankingUpdatePacket(this); }

        public GGDmgRankingUpdatePacket(GGDmgRankingUpdatePacket other) : this()
        {
            name_ = other.name_;
            dmg_ = other.dmg_;
            type_ = other.type_;
            data_ = other.data_;
        }

        public override bool Equals(object other) { return Equals(other as GGDmgRankingUpdatePacket); }
        
        public bool Equals(GGDmgRankingUpdatePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GGDmgRankingUpdatePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
