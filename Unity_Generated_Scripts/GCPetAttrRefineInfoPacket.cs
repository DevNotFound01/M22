// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCPetAttrRefineInfoPacket : IMessage<GCPetAttrRefineInfoPacket>
    {
        private static readonly MessageParser<GCPetAttrRefineInfoPacket> _parser = new MessageParser<GCPetAttrRefineInfoPacket>(() => new GCPetAttrRefineInfoPacket());
        
        public static MessageParser<GCPetAttrRefineInfoPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCPetAttrRefineInfoPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint index_;
        public uint Index
        {
            get { return index_; }
            set { index_ = value; }
        }

        private long cost_;
        public long Cost
        {
            get { return cost_; }
            set { cost_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<TRefineMaterial> materials_ = new Google.Protobuf.Collections.RepeatedField<TRefineMaterial>();
        public Google.Protobuf.Collections.RepeatedField<TRefineMaterial> Materials { get { return materials_; } }

        public GCPetAttrRefineInfoPacket Clone() { return new GCPetAttrRefineInfoPacket(this); }

        public GCPetAttrRefineInfoPacket(GCPetAttrRefineInfoPacket other) : this()
        {
            index_ = other.index_;
            cost_ = other.cost_;
            materials_.Add(other.materials_);
        }

        public override bool Equals(object other) { return Equals(other as GCPetAttrRefineInfoPacket); }
        
        public bool Equals(GCPetAttrRefineInfoPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCPetAttrRefineInfoPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
