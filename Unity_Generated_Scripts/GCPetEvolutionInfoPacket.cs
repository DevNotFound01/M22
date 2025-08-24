// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCPetEvolutionInfoPacket : IMessage<GCPetEvolutionInfoPacket>
    {
        private static readonly MessageParser<GCPetEvolutionInfoPacket> _parser = new MessageParser<GCPetEvolutionInfoPacket>(() => new GCPetEvolutionInfoPacket());
        
        public static MessageParser<GCPetEvolutionInfoPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCPetEvolutionInfoPacket() { OnConstruction(); }

        partial void OnConstruction();

        private long cost_;
        public long Cost
        {
            get { return cost_; }
            set { cost_ = value; }
        }

        private uint prob_;
        public uint Prob
        {
            get { return prob_; }
            set { prob_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<TRefineMaterial> materials_ = new Google.Protobuf.Collections.RepeatedField<TRefineMaterial>();
        public Google.Protobuf.Collections.RepeatedField<TRefineMaterial> Materials { get { return materials_; } }

        public GCPetEvolutionInfoPacket Clone() { return new GCPetEvolutionInfoPacket(this); }

        public GCPetEvolutionInfoPacket(GCPetEvolutionInfoPacket other) : this()
        {
            cost_ = other.cost_;
            prob_ = other.prob_;
            materials_.Add(other.materials_);
        }

        public override bool Equals(object other) { return Equals(other as GCPetEvolutionInfoPacket); }
        
        public bool Equals(GCPetEvolutionInfoPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCPetEvolutionInfoPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
