// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class TRefineTable : IMessage<TRefineTable>
    {
        private static readonly MessageParser<TRefineTable> _parser = new MessageParser<TRefineTable>(() => new TRefineTable());
        
        public static MessageParser<TRefineTable> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public TRefineTable() { OnConstruction(); }

        partial void OnConstruction();

        private uint id_;
        public uint Id
        {
            get { return id_; }
            set { id_ = value; }
        }

        private uint material_count_;
        public uint MaterialCount
        {
            get { return material_count_; }
            set { material_count_ = value; }
        }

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

        public TRefineTable Clone() { return new TRefineTable(this); }

        public TRefineTable(TRefineTable other) : this()
        {
            id_ = other.id_;
            material_count_ = other.material_count_;
            cost_ = other.cost_;
            prob_ = other.prob_;
            materials_.Add(other.materials_);
        }

        public override bool Equals(object other) { return Equals(other as TRefineTable); }
        
        public bool Equals(TRefineTable other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(TRefineTable other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
